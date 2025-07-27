using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class ApproveBloodRequestDTO
    {
        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string Status { get; set; } = null!; 

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
    }
}
