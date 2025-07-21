
namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendConfirmationEmail(int value, DateOnly date, string? location, string toEmail);
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
