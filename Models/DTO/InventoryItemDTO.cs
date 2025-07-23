using System.ComponentModel.DataAnnotations;

namespace BloodDonationSupportSystem.Models.DTO
{
    public class InventoryItemDTO
    {
        public string Address { get; set; } = string.Empty;

        public string BloodType { get; set; } = string.Empty;

        public string ComponentType { get; set; } = string.Empty;

        public int Units { get; set; }

        public InventoryItemDTO() { }

        public InventoryItemDTO(string address, string bloodType, string componentType, int units)
        {
            Address = address;
            BloodType = bloodType;
            ComponentType = componentType;
            Units = units;
        }
    }
}
