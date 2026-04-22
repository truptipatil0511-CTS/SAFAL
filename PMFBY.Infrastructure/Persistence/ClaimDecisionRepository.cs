using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class ClaimDecisionRepository : IClaimDecisionRepository
    {
        private readonly PMFBYDbContext _db;
        public ClaimDecisionRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(ClaimDecision decision)
        {
            if (decision.DecisionId == Guid.Empty) decision.DecisionId = Guid.NewGuid();
            _db.ClaimDecisions.Add(decision);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<ClaimDecision>> GetByClaimIdAsync(Guid claimId)
        {
            return await _db.ClaimDecisions.AsNoTracking().Where(d => d.ClaimId == claimId).ToListAsync();
        }
    }
}