namespace DuyBranch.Models.DTO
{
    //public class AuthResultDTO
    //{
    //    public bool IsValid { get; set; }
    //    public string Role { get; set; } = string.Empty;
    //    public int Id { get; set; }

    //}

    public class AuthResultDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }
}
