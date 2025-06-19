using DuyBranch.Models.Enums;

namespace DuyBranch.Models.DTO
{
    public class UpdateBloodRequestDTO
    {
        public int RecipientID { get; set; }
        public string BloodType { get; set; }
        public int Quantity { get; set; }
        public DateTime RequestDate { get; set; }
        public BloodRequestEmergencyLevel EmergencyLevel { get; set; }
        public BloodRequestStatus Status { get; set; }
    }

}
