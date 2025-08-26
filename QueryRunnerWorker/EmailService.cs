using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;

public class EmailService
{
  private readonly IConfiguration _configuration;

  public EmailService(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  public async Task SendEmailAsync(string to, string subject, string body)
  {
    var emailSettings = _configuration.GetSection("Email");
    var message = new MimeMessage();
    message.From.Add(new MailboxAddress(emailSettings["SenderName"], emailSettings["SenderEmail"]));
    message.To.Add(MailboxAddress.Parse(to));
    message.Subject = subject;

    message.Body = new TextPart("plain") { Text = body };

    using var client = new SmtpClient();
    await client.ConnectAsync(emailSettings["SmtpServer"], int.Parse(emailSettings["Port"]), MailKit.Security.SecureSocketOptions.StartTls);

    await client.AuthenticateAsync(emailSettings["SenderEmail"], emailSettings["SenderPassword"]);
    await client.SendAsync(message);
    await client.DisconnectAsync(true);
  }
}
