using DuyBranch.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    public class CreateBloodRequestDTO
    {
        [Required]
        public int RecipientID { get; set; }
       
        [Required]
        [EnumDataType(typeof(BloodTypeEnum))]
        public BloodTypeEnum BloodType { get; set; }
        
        [Required(ErrorMessage = "Blood component type is required.")]
        [EnumDataType(typeof(BloodComponentTypeEnum), ErrorMessage = "Invalid blood component type.")]
        public BloodComponentTypeEnum BloodComponentType { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Emergency level is required.")]
        [EnumDataType(typeof(BloodRequestEmergencyLevel), ErrorMessage = "Invalid emergency level.")]
        public BloodRequestEmergencyLevel EmergencyLevel { get; set; }
        
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;
    }
}
