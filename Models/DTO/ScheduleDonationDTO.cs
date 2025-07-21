using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class ScheduleDonationDTO
    {
        [Required]
        public int DonorId { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        [Required]
        public int StaffId { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Notes { get; set; }   // ← thêm dòng này
    }
}
