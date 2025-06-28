namespace DuyBranch.Services.Interfaces
{
    public interface IEmailTempRenderer
    {
        Task<bool> SendRenderedEmailTemplateAsync(string templateName, string toEmail, object dataModel);
    }
}
