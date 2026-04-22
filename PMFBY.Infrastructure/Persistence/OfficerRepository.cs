using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class OfficerRepository : IOfficerRepository
    {
        private readonly PMFBYDbContext _db;
        public OfficerRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(Officer officer)
        {
            if (officer.OfficerId == Guid.Empty) officer.OfficerId = Guid.NewGuid();
            _db.Officers.Add(officer);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Officer>> GetAllAsync()
        {
            return await _db.Officers.AsNoTracking().ToListAsync();
        }

        public async Task<Officer?> GetByIdAsync(Guid id)
        {
            return await _db.Officers.AsNoTracking().FirstOrDefaultAsync(f => f.OfficerId == id);
        }
    }
}