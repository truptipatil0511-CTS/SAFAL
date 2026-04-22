using System;

namespace PMFBY.Domain.Entities
{
    public class ClaimImage
    {
        public Guid ImageId { get; set; }
        public Guid ClaimId { get; set; }
        public string BlobUrl { get; set; } = null!;
        public decimal? ImageQualityScore { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}