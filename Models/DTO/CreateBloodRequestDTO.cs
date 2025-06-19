using DuyBranch.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    public class CreateBloodRequestDTO
    {
        public int RecipientID { get; set; }

        [Required(ErrorMessage = "Blood type is required.")]
        public string BloodType { get; set; } = null!;

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Emergency level is required.")]
        [EnumDataType(typeof(BloodRequestEmergencyLevel), ErrorMessage = "Invalid emergency level.")]
        public BloodRequestEmergencyLevel EmergencyLevel { get; set; }

        public BloodRequestStatus Status { get; set; }
    }
}
