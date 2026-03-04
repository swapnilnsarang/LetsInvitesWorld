using System.Net;
using System.Net.Mail;

namespace LetsInvitesWorld.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendWithAttachmentAsync(string to, string subject, string body, string filePath)
        {
            // Parse port safely
            if (!int.TryParse(_config["Smtp:Port"], out int port))
                port = 587; // fallback default

            var smtp = new SmtpClient(_config["Smtp:Host"])
            {
                Port = port,
                Credentials = new NetworkCredential(
                    _config["Smtp:Username"],
                    _config["Smtp:Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_config["Smtp:From"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(to);

            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                mail.Attachments.Add(new Attachment(filePath));

            await smtp.SendMailAsync(mail);
        }


        public async Task SendWithAttachmentAsync(string to, string subject, string body, byte[] fileBytes, string fileName)
        {
            if (!int.TryParse(_config["Smtp:Port"], out int port))
                port = 587;

            using var smtp = new SmtpClient(_config["Smtp:Host"])
            {
                Port = port,
                Credentials = new NetworkCredential(
                    _config["Smtp:Username"],
                    _config["Smtp:Password"]),
                EnableSsl = true
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(_config["Smtp:From"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(to);

            using var stream = new MemoryStream(fileBytes);
            mail.Attachments.Add(new Attachment(stream, fileName, "application/pdf"));

            await smtp.SendMailAsync(mail);
        }
    }
}
