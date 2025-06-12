namespace DuyBranch.Models.DTO
{
    public class UpdateBloodRequestDTO
    {
        public int RecipientID { get; set; }
        public string BloodType { get; set; }
        public int Quantity { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
    }

}
