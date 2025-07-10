using System.ComponentModel.DataAnnotations;
using DuyBranch.Models.Enums;

namespace DuyBranch.Models.DTO
{
    public class CreateEmergencyBloodRequestDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        [Required]
        public string Gender { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; } = null!;

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [Required]
        public BloodTypeEnum BloodType { get; set; }

        [Required(ErrorMessage = "Blood component type is required.")]
        [EnumDataType(typeof(BloodComponentTypeEnum), ErrorMessage = "Invalid blood component type.")]
        public BloodComponentTypeEnum BloodComponentType { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }

        [Required]
        public BloodRequestEmergencyLevel EmergencyLevel { get; set; } = BloodRequestEmergencyLevel.Emergency;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}