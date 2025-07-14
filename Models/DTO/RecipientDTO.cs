namespace DuyBranch.Models.DTO
{
    public class RecipientDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string? BloodType { get; set; }

        public DateOnly? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string? MedicalCondition { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
    }
}
