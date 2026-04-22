using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;   

namespace PMFBY.Infrastructure.Persistence
{
    public class ContextualDataRepository : IContextualDataRepository
    {
        private readonly PMFBYDbContext _db;
        public ContextualDataRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(ContextualData data)
        {
            if (data.ContextId == Guid.Empty) data.ContextId = Guid.NewGuid();
            _db.ContextualDatas.Add(data);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<ContextualData>> GetByClaimIdAsync(Guid claimId)
        {
            return await _db.ContextualDatas.AsNoTracking().Where(c => c.ClaimId == claimId).ToListAsync();
        }
    }
}