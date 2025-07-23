using BloodDonationSupportSystem.Services.Interfaces;
using Scriban;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class EmailTempRenderer : IEmailTempRenderer
    {
        private readonly IEmailService _emailService;
        private readonly IEmailTempService _emailTempService;
        private readonly ILogger<EmailTempRenderer> _logger;
        public EmailTempRenderer(IEmailService emailService, IEmailTempService emailTempService, ILogger<EmailTempRenderer> logger)
        {
            _emailService = emailService;
            _emailTempService = emailTempService;
            _logger = logger;
        }

        public async Task<bool> SendRenderedEmailTemplateAsync(string templateName, string toEmail, object dataModel)
        {
            var tpl = await _emailTempService.GetByNameAsync(templateName);
            if (tpl == null)
            {
                _logger.LogWarning($"Mẫu email '{templateName}' không tìm thấy.");
                return false;
            }
            try
            {
                string subject = tpl.Subject.Contains("{{")
                                ? Template.Parse(tpl.Subject).Render(dataModel, member => member.Name)
                                : tpl.Subject;
                var body = Template.Parse(tpl.Body).Render(dataModel, member => member.Name); // thay đổi cái template trong body thành giá trị có trong dataModel
                await _emailService.SendEmailAsync(toEmail, subject, body);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi hiển thị hoặc gửi mẫu email: {templateName}");
                return false;
            }
        }
    }
}
