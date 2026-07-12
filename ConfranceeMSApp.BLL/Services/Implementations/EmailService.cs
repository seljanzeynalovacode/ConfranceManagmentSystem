using ConfranceeMSApp.BLL.Services.Interfaces;
using System.Net;
using System.Net.Mail;

namespace ConfranceeMSApp.BLL.Services.Implementations
{
    public class EmailService : IEmailSenderService
    {
        public async Task SendEmailAsync(string toEmail, string Content)
        {
            var fromEmail = "seljanaz@code.edu.az";
            const string appPassword = "kprn huje wijc slvl"; // Google App Password bura yazılır

            try
            {
                using (var client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(fromEmail, appPassword);

                    var mailMessage = new MailMessage(
                        from: fromEmail,
                        to: toEmail,
                        subject: "Conference Management System Notification",
                        body: Content
                    )
                    {
                        IsBodyHtml = true
                    };

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email göndərilərkən xəta baş verdi: {ex.Message}");
                throw;
            }
        }
    }
}