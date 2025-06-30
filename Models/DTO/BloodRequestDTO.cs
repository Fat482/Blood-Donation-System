using DuyBranch.Models.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Models.DTO
{
    public class BloodRequestDTO
    {
        public int RequestID { get; set; }
        public int RecipientID { get; set; }
        public string BloodType { get; set; } = null!;
        public int Quantity { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RecipientFullName { get; set; }  // Nullable hoặc chỉ trong DTO trả về
        public string? RecipientEmail { get; set; }
        public BloodRequestEmergencyLevel EmergencyLevel { get; set; }
        public BloodRequestStatus Status { get; set; }
        public string? Description { get; set; } = null!;
        public bool IsAvailable { get; set; }
    }

}

