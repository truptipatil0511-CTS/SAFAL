using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class ClaimsRepository : IClaimsRepository
    {
        private readonly PMFBYDbContext _db;
        public ClaimsRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(Claim claim)
        {
            if (claim.ClaimId == Guid.Empty) claim.ClaimId = Guid.NewGuid();
            _db.Claims.Add(claim);
            await _db.SaveChangesAsync();
        }

        public async Task<Claim?> GetByIdAsync(Guid id)
        {
            return await _db.Claims.AsNoTracking().FirstOrDefaultAsync(c => c.ClaimId == id);
        }

        public async Task<IEnumerable<Claim>> GetPendingAsync()
        {
            return await _db.Claims.AsNoTracking()
                .Where(c => c.ClaimStatus == "Submitted" || c.ClaimStatus == "UnderReview")
                .ToListAsync();
        }

        public async Task UpdateAsync(Claim claim)
        {
            _db.Claims.Update(claim);
            await _db.SaveChangesAsync();
        }
    }
}