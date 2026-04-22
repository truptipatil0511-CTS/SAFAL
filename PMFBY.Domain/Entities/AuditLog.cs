using System;

namespace PMFBY.Domain.Entities
{
    public class AuditLog
    {
        public Guid AuditId { get; set; }
        public string EntityType { get; set; } = null!;
        public Guid EntityId { get; set; }
        public string Action { get; set; } = null!;
        public string PerformedBy { get; set; } = null!;
        public string? Details { get; set; }
        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
    }
}