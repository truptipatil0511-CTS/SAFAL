using System;

namespace PMFBY.Domain.Entities
{
    public class AIAnalysisResult
    {
        public Guid AnalysisId { get; set; }
        public Guid ClaimId { get; set; }
        public string StressIndicators { get; set; } = null!; // JSON
        public string DetectedAnomalies { get; set; } = null!; // JSON
        public string ModelVersion { get; set; } = null!;
        public DateTime AnalysisTimestamp { get; set; } = DateTime.UtcNow;
    }
}