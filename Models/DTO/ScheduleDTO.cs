namespace BloodDonationSupportSystem.Models.DTO
{
    public class ScheduleDTO
    {
        public int ScheduleId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Type { get; set; } = null!;
        public string? Location { get; set; }
        public string? Status { get; set; }
        public int? StaffId { get; set; }
        public int? DonorId { get; set; }
        public int? RecipientId { get; set; }
        public string? StaffName { get; set; }
        public string? DonorName { get; set; }
        public string? RecipientName { get; set; }
        public string? BloodType { get; set; }
        public string? Notes { get; set; }
    }
}
