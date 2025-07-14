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
        public string BloodComponentType { get; set; }
        public int Quantity { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RecipientFullName { get; set; }  
        public string? RecipientEmail { get; set; }
        public string EmergencyLevel { get; set; }
        public string Status { get; set; }
        public string? Description { get; set; } = null!;
        public bool IsAvailable { get; set; }
        public int RequestBy { get; set; }
    }
}

