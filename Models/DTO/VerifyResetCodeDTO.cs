namespace DuyBranch.Models.DTO
{
    public class VerifyResetCodeDTO
    {
        public string EmailOrPhone { get; set; } = null!;
        public string Code { get; set; } = null!;
    }
}
