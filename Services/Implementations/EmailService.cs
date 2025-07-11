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

        public async Task SendConfirmationEmail(int value, DateOnly date, string? location)
        {
            string subject = "Xác nhận đơn đăng ký hiến máu của bạn đã được duyệt";
            string formattedDate = date.ToString("dd/MM/yyyy");
            string body = $@"
        <p>Chào bạn,</p>
        <p>Đơn đăng ký hiến máu của bạn với mã <strong>#{value}</strong> đã được <strong>duyệt</strong>.</p>
        <p>Thông tin chi tiết:</p>
        <ul>
            <li><strong>Ngày hiến máu:</strong> {formattedDate}</li>
            <li><strong>Địa điểm:</strong> {location}</li>
        </ul>
        <p>Xin cảm ơn bạn đã tham gia hoạt động hiến máu cứu người!</p>
        <p>Trân trọng,<br/>{_emailsetting.SenderName}</p>";

            // Bạn cần có email người nhận, ví dụ như:
            string toEmail = "donor@example.com"; // ← Thay thế bằng email thật từ DB hoặc input

            await SendEmailAsync(toEmail, subject, body);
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
            Console.WriteLine($"Email gửi tới {toEmail} với chủ đề: {subject}.");
        }
    }
}
