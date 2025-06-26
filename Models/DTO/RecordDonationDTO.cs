using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    public class RecordDonationDTO
    {
        [Required]
        public int DonorId { get; set; }

        [Required]
        public int ScheduleId { get; set; }

        [Required]
        [Range(100, 600)] // volume in ml
        public int Volume { get; set; }

        [Required]
        public int StaffId { get; set; }

        [Required]
        public string ComponentType { get; set; } = "Whole Blood";
    }
}