using System;

namespace PMFBY.Domain.Entities
{
    public class ClaimDecision
    {
        public Guid DecisionId { get; set; }
        public Guid ClaimId { get; set; }
        public Guid OfficerId { get; set; }
        public string Decision { get; set; } = null!;
        public string DecisionReason { get; set; } = null!;
        public DateTime DecisionDate { get; set; } = DateTime.UtcNow;
    }
}