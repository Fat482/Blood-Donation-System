namespace BloodDonationSupportSystem.Models.DTO
{
    public class StaffDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; } 
        public bool IsActive { get; set; }
        public string Address { get; set; } = string.Empty; 

    }
}
