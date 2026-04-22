using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class ExplainabilityRepository : IExplainabilityRepository
    {
        private readonly PMFBYDbContext _db;
        public ExplainabilityRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(ExplainabilityNarrative narrative)
        {
            if (narrative.NarrativeId == Guid.Empty) narrative.NarrativeId = Guid.NewGuid();
            _db.ExplainabilityNarratives.Add(narrative);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<ExplainabilityNarrative>> GetByClaimIdAsync(Guid claimId)
        {
            return await _db.ExplainabilityNarratives.AsNoTracking().Where(n => n.ClaimId == claimId).ToListAsync();
        }
    }
}