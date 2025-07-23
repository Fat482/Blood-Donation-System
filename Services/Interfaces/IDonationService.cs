using BloodDonationSupportSystem.Models.DTO;

namespace BloodDonationSupportSystem.Services.Interfaces
{
    public interface IDonationService
    {
        Task ConfirmScheduleAsync(int scheduleId); // Xác nhận lịch hẹn
        Task RecordHealthScreeningAsync(HealthScreeningDTO dto); // Ghi nhận kiểm tra sức khỏe
        Task RecordDonationAsync(RecordDonationDTO dto); // Ghi nhận hiến máu
    }
}

