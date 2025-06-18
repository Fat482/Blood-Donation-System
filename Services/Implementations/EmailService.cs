using DuyBranch.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
using DuyBranch.Models.Integration;

namespace DuyBranch.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly EmailSetting _emailsetting;
        public EmailService(IOptions<EmailSetting> emailsetting)
        {
            _emailsetting = emailsetting.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var mail = new MailMessage()
            {
                From = new MailAddress(_emailsetting.SenderEmail, _emailsetting.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mail.To.Add(toEmail);
            var smtp = new SmtpClient(_emailsetting.SmtpServer, _emailsetting.SmtpPort)
            {
                Credentials = new NetworkCredential(_emailsetting.SenderEmail, _emailsetting.Password),
                EnableSsl = true
            };
            await smtp.SendMailAsync(mail);
            Console.WriteLine($"Email sent to {toEmail} with subject: {subject}.");
        }
    }
}
