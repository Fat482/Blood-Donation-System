using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class RecordDonationDTO
    {
        public int DonorId { get; set; }
        public int ScheduleId { get; set; }
        public int StaffId { get; set; }
        public int Volume { get; set; }
        public string? Notes { get; set; }

        public string ComponentType { get; set; } = "Whole Blood";
    }
}