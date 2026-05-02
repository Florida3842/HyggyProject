using System.Net;
using System.Net.Mail;

namespace HyggyProject.Services
{
    public interface IEmailSender
    {
        Task SendAsync(string to, string subject, string body);
    }

    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var section = _configuration.GetSection("Email");
            var host = section["Host"];
            var from = section["From"];

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            {
                _logger.LogInformation("Email delivery is not configured. Message to {Email}: {Subject}. Body: {Body}", to, subject, body);
                return;
            }

            var port = int.TryParse(section["Port"], out var parsedPort) ? parsedPort : 587;
            var enableSsl = !bool.TryParse(section["EnableSsl"], out var parsedSsl) || parsedSsl;

            using var message = new MailMessage(from, to, subject, body);
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl
            };

            var username = section["Username"];
            var password = section["Password"];
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            await client.SendMailAsync(message);
        }
    }
}
