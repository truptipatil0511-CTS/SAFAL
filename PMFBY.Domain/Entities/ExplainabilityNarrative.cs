using System;

namespace PMFBY.Domain.Entities
{
    public class ExplainabilityNarrative
    {
        public Guid NarrativeId { get; set; }
        public Guid ClaimId { get; set; }
        public string GeneratedText { get; set; } = null!;
        public string ModelName { get; set; } = null!;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}