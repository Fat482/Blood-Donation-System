using DuyBranch.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    public class UpdateBloodRequestDTO
    {
        [Required]
        public int RecipientID { get; set; }
        [Required]
        [EnumDataType(typeof(BloodTypeEnum))]
        public string BloodType { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Blood component type is required.")]
        public string BloodComponentType { get; set; }

        [Required(ErrorMessage = "RequestDate is required.")]
        public DateTime RequestDate { get; set; }

        [Required(ErrorMessage = "Emergency level is required.")]
        public string EmergencyLevel { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

    }

}
