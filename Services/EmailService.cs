using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace EcomSaaS.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string toEmail, string subject, string body)
        {
            var displayName = _config["MailSettings:DisplayName"];
            var fromEmail = _config["MailSettings:From"];
            var host = _config["MailSettings:Host"];
            var port = int.Parse(_config["MailSettings:Port"]);
            var password = _config["MailSettings:Password"];

            using (var client = new SmtpClient(host, port))
            {
                client.Credentials = new NetworkCredential(fromEmail, password);
                client.EnableSsl = true;

                var mailMessage = new MailMessage()
                {
                    From = new MailAddress(fromEmail, displayName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
            }
        }
    }
}
