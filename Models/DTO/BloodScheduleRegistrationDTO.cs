namespace DuyBranch.Models.DTO
{
    public class BloodScheduleRegistrationDTO
    {
        public int UserId { get; set; }         
        public string? Role { get; set; }       
        public int StaffId { get; set; }        
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string? Location { get; set; }
        public string? Notes { get; set; }
    }
}
