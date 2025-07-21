using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
using BloodDonationSupportSystem.Models.Integration;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly EmailSetting _emailsetting;
        public EmailService(IOptions<EmailSetting> emailsetting)
        {
            _emailsetting = emailsetting.Value;
        }

        public async Task SendConfirmationEmail(int value, DateOnly date, string? location, string toEmail)
        {
            string subject = "Xác nhận đơn đăng ký hiến máu của bạn đã được duyệt";
            string formattedDate = date.ToString("dd/MM/yyyy");

            string body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; }}
                        .container {{
                            max-width: 600px;
                            margin: auto;
                            padding: 20px;
                            border: 1px solid #ddd;
                            border-radius: 8px;
                            background-color: #f9f9f9;
                        }}
                        .highlight {{ font-weight: bold; color: #d32f2f; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <p>Chào bạn,</p>

                        <p>Đơn đăng ký hiến máu của bạn với mã <span class='highlight'>#{value}</span> đã được <strong>duyệt</strong>.</p>

                        <p><strong>Thông tin chi tiết:</strong></p>
                        <ul>
                            <li><strong>Ngày hiến máu:</strong> {formattedDate}</li>
                            <li><strong>Địa điểm:</strong> {location}</li>
                        </ul>

                        <p>Xin chân thành cảm ơn bạn đã tham gia hoạt động hiến máu cứu người! Chúng tôi rất trân trọng sự đóng góp của bạn.</p>

                        <p>Trân trọng,<br/><strong>{_emailsetting.SenderName}</strong></p>
                    </div>
                </body>
                </html>";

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
