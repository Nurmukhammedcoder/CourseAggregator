using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;
using CourseAggregator.Models;
namespace CourseAggregator.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("CourseAggregator", _config["EmailSettings:SenderEmail"]));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            message.Body = new TextPart("html") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(_config["EmailSettings:SmtpServer"],
                int.Parse(_config["EmailSettings:SmtpPort"]), false);
            await client.AuthenticateAsync(_config["EmailSettings:SenderEmail"],
                _config["EmailSettings:SenderPassword"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}