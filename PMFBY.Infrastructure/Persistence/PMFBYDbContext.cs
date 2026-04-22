using Microsoft.EntityFrameworkCore;
using PMFBY.Domain.Entities;

namespace PMFBY.Infrastructure.Persistence
{
    public class PMFBYDbContext : DbContext
    {
        public PMFBYDbContext(DbContextOptions<PMFBYDbContext> options) : base(options) { }

        public DbSet<Farmer> Farmers { get; set; } = null!;
        public DbSet<Farm> Farms { get; set; } = null!;
        public DbSet<Officer> Officers { get; set; } = null!;
        public DbSet<Claim> Claims { get; set; } = null!;
        public DbSet<ClaimImage> ClaimImages { get; set; } = null!;
        public DbSet<AIAnalysisResult> AIAnalysisResults { get; set; } = null!;
        public DbSet<ContextualData> ContextualData { get; set; } = null!;
        public DbSet<ExplainabilityNarrative> ExplainabilityNarratives { get; set; } = null!;
        public DbSet<ClaimDecision> ClaimDecisions { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PMFBYDbContext).Assembly);
        }
    }
}