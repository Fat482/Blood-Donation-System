using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class UpdateEmailTempDTO
    {
        [Required]
        [StringLength(150)]
        public string Subject { get; set; }
        [Required]
        public string Body { get; set; }
    }
}
