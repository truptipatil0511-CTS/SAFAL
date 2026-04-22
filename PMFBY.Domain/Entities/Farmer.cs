using System;
using System.Collections.Generic;

namespace PMFBY.Domain.Entities
{
    public class Farmer
    {
        public Guid FarmerId { get; set; }
        public string Name { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public string? AadhaarNumber { get; set; }
        public string? Address { get; set; }
        public string District { get; set; } = null!;
        public string State { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Soft delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Navigation: one farmer can have many farms
        public ICollection<Farm> Farms { get; set; } = new List<Farm>();
    }
}