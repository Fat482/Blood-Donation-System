namespace DuyBranch.Models.DTO
{
    public class AuthResultDTO
    {
        public bool IsValid { get; set; }
        public string Role { get; set; } = string.Empty;
        public int Id { get; set; }

    }
}
