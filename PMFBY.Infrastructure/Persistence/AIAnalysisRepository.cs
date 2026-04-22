using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class AIAnalysisRepository : IAIAnalysisRepository
    {
        private readonly PMFBYDbContext _db;
        public AIAnalysisRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(AIAnalysisResult result)
        {
            if (result.AnalysisId == Guid.Empty) result.AnalysisId = Guid.NewGuid();
            _db.AIAnalysisResults.Add(result);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<AIAnalysisResult>> GetByClaimIdAsync(Guid claimId)
        {
            return await _db.AIAnalysisResults.AsNoTracking().Where(r => r.ClaimId == claimId).ToListAsync();
        }
    }
}