using System;

namespace PMFBY.Domain.Entities
{
    public class Claim
    {
        public Guid ClaimId { get; set; }
        public Guid FarmerId { get; set; }

        public string CropType { get; set; } = null!;
        public DateOnly SowingDate { get; set; }
        public DateOnly IncidentDate { get; set; }

        public string ClaimStatus { get; set; } = "Submitted";

        public decimal? SeverityScore { get; set; }
        public decimal? ConfidenceScore { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    }
}