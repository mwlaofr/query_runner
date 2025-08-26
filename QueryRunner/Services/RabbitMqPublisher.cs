using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

public class RabbitMqPublisher
{
  private readonly string _hostname;
  private readonly string _queueName;

  public RabbitMqPublisher(string hostname = "localhost", string queueName = "query-results")
  {
    _hostname = hostname;
    _queueName = queueName;
  }

  public void Publish(QueryMessage message)
  {
    var factory = new ConnectionFactory() { HostName = _hostname };
    using var connection = factory.CreateConnection();
    using var channel = connection.CreateModel();

    channel.QueueDeclare(queue: _queueName, durable: false, exclusive: false, autoDelete: false);

    var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

    channel.BasicPublish(exchange: "", routingKey: _queueName, basicProperties: null, body: body);
  }
}
