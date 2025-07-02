using DuyBranch.Models.Enums;

namespace DuyBranch.Models.DTO
{
    public class ApproveBloodRequestDTO
    {
        public BloodRequestApprovalStatusEnum Status { get; set; }
        public string? Notes { get; set; }
    }
}
