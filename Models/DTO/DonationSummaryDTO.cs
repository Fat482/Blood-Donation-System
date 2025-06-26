using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    public class DonationSummaryDTO
    {
        public string Period { get; set; } = string.Empty;

        public int TotalDonations { get; set; }

        public DonationSummaryDTO() { }

        public DonationSummaryDTO(string period, int totalDonations)
        {
            Period = period;
            TotalDonations = totalDonations;
        }
    }
}
