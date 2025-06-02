using System.ComponentModel.DataAnnotations;

namespace DuyBranch.Models.DTO
{
    public class UpdateDonorDTO
    {
        public string? FullName { get; set; }
        [Phone]
        public string? Phone { get; set; }
        public string? Address { get; set; }

    }
}
