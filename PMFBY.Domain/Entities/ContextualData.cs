using System;

namespace PMFBY.Domain.Entities
{
    public class ContextualData
    {
        public Guid ContextId { get; set; }
        public Guid ClaimId { get; set; }
        public decimal WeatherDeviationScore { get; set; }
        public decimal? RainfallVariance { get; set; }
        public decimal YieldBenchmarkValue { get; set; }
        public string DataSource { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}