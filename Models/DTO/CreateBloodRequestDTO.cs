using DuyBranch.Models.Enums;

namespace DuyBranch.Models.DTO
{
    public class CreateBloodRequestDTO
    {
        public int RecipientID { get; set; }
        public string BloodType { get; set; } = null!;
        public int Quantity { get; set; }
        public DateTime? RequestDate { get; set; }
        public BloodRequestStatus? Status { get; set; }
    }
}
