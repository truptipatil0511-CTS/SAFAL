using System;

namespace PMFBY.Application.DTOs
{
    public class FarmerDto
    {
        public Guid FarmerId { get; set; }
        public string Name { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public string? AadhaarNumber { get; set; }
        public string? Address { get; set; }
        public string District { get; set; } = null!;
        public string State { get; set; } = null!;
    }
}