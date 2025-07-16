using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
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
