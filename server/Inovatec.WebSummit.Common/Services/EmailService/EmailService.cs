using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Services.EmailService;
using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var fromEmail = ConfigProvider.Email;
        var password = ConfigProvider.Password;
        var smtpUrl = ConfigProvider.SmtpUrl;
        var smtpPort = ConfigProvider.SmtpPort;

        var message = new MailMessage(fromEmail, toEmail)
        {
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        using (var client = new SmtpClient(smtpUrl, smtpPort)
        {
            Credentials = new NetworkCredential(fromEmail, password),
            EnableSsl = true
        })
        {
            await client.SendMailAsync(message);
        }
    }
}
