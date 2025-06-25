namespace DuyBranch.Models.DTO
{
    public class AssignWorkshiftDTO
    {
        public int StaffId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Location { get; set; } // room
    }

}
