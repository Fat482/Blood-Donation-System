using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DuyBranch.Models.Entities
{
    [Table("BloodRequest")]
    public class BloodRequest
    {
        public int RequestId { get; set; }
        public int RecipientId { get; set; }
        public string BloodType { get; set; } = null!;
        public int Quantity { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? Status { get; set; }
        public string EmergencyLevel { get; set; } = null!;
        public string Description { get; set; } = null!;
        public Boolean isAvailable { get; set; } = true;
        public virtual User? Recipient { get; set; }

    }
}
