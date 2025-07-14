using DuyBranch.Models.Enums;

namespace DuyBranch.Models.DTO
{
    public class ApproveBloodRequestDTO
    {
        public string Status { get; set; } = null!; 
        public string? Notes { get; set; }
    }
}
