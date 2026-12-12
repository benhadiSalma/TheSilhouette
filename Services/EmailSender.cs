using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace TheSilhouette.Services
{
    // Verstuurt e-mails via een beveiligde SMTP-verbinding.
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(
            IConfiguration configuration,
            ILogger<EmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        // Verstuurt een HTML-e-mail op asynchrone wijze.
        public async Task SendEmailAsync(
            string email,
            string subject,
            string htmlMessage)
        {
            // Leest de instellingen uit de beveiligde configuratie.
            var host = _configuration["Smtp:Host"]
                ?? "smtp.gmail.com";

            var port = _configuration.GetValue<int>(
                "Smtp:Port", 587);

            var senderEmail = _configuration["Smtp:Email"];
            var password = _configuration["Smtp:Password"];

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "De SMTP-instellingen ontbreken.");
            }

            using var message = new MailMessage
            {
                From = new MailAddress(
                    senderEmail, "TheSilhouette"),

                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };

            message.To.Add(email);

            // Configureert de beveiligde SMTP-verbinding.
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    senderEmail, password)
            };

            try
            {
                using var cancellation =
                    new CancellationTokenSource(
                        TimeSpan.FromSeconds(30));

                await client.SendMailAsync(
                    message, cancellation.Token);

                _logger.LogInformation(
                    "E-mail succesvol verzonden.");
            }
            catch (Exception ex)
            {
                // Gevoelige gegevens worden niet gelogd.
                _logger.LogError(
                    "E-mailverzending mislukt: {ErrorType}",
                    ex.GetType().Name);

                throw;
            }
        }
    }
}