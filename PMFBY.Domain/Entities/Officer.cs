using System;

namespace PMFBY.Domain.Entities
{
    public class Officer
    {
        public Guid OfficerId { get; set; }
        public string Name { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}