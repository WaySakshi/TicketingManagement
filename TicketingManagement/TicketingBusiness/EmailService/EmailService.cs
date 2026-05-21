using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace TicketingBusiness.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var settings = _configuration.GetSection("EmailSettings");

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(
                    settings["FromEmail"],
                    settings["FromName"]
                );

                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient(settings["SmtpServer"]))
                {
                    smtp.Port = int.Parse(settings["Port"]);
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(
                        settings["Username"],
                        settings["Password"]
                    );
                    smtp.EnableSsl = bool.Parse(settings["EnableSSL"]);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                    await smtp.SendMailAsync(mail);
                }
            }
        }
    }
}
