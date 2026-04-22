using System;

namespace PMFBY.Domain.Entities
{
    public class Farm
    {
        public Guid FarmId { get; set; }
        public Guid FarmerId { get; set; }

        public string SurveyNumber { get; set; } = null!; // replaced Name with SurveyNumber
        public string? Address { get; set; }
        public decimal? AreaHectares { get; set; }
        public string? CropType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Farmer? Farmer { get; set; }
    }
}
