
namespace DuyBranch.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendConfirmationEmail(int value, DateOnly date, string? location);
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
