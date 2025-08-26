using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

public class Worker : IHostedService
{
  private readonly IConfiguration _configuration;
  private readonly EmailService _emailService;
  private IConnection? _connection;
  private IModel? _channel;

  public Worker(IConfiguration configuration, EmailService emailService)
  {
    _configuration = configuration;
    _emailService = emailService;
  }

  public Task StartAsync(CancellationToken cancellationToken)
  {
    var factory = new ConnectionFactory() { HostName = _configuration["RabbitMQ:HostName"] };
    _connection = factory.CreateConnection();
    _channel = _connection.CreateModel();

    var queueName = _configuration["RabbitMQ:QueueName"];
    _channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false);

    var consumer = new EventingBasicConsumer(_channel);
    consumer.Received += async (model, ea) =>
{
  try
  {
    var body = ea.Body.ToArray();
    var messageJson = Encoding.UTF8.GetString(body);
    var message = JsonSerializer.Deserialize<QueryMessage>(messageJson);

    if (message != null && message.Emails.Any())
    {
      foreach (var email in message.Emails)
      {
        var subject = message.Status == "Success"
            ? "✅ Sua query foi executada com sucesso"
            : "❌ Ocorreu um erro ao executar sua query";

        var content = message.Status == "Success"
            ? $"Query executada:\n{message.Query}\n\n✅ Resultado:\n{message.Result}"
            : $"Query executada:\n{message.Query}\n\n❌ Erro:\n{message.Result}";

        await _emailService.SendEmailAsync(email, subject, content);
        Console.WriteLine($"📧 E-mail enviado para {email}");
      }
    }

    else
    {
      Console.WriteLine("⚠️ Mensagem recebida era nula ou inválida.");
    }
  }
  catch (Exception ex)
  {
    Console.WriteLine($"❌ Erro ao processar mensagem: {ex.Message}");
  }
};

    _channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);
    Console.WriteLine("🟢 Worker rodando e escutando a fila RabbitMQ...");
    return Task.CompletedTask;
  }

  public Task StopAsync(CancellationToken cancellationToken)
  {
    _channel?.Close();
    _connection?.Close();
    return Task.CompletedTask;
  }
}
