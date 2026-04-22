using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class FarmerRepository : IFarmerRepository
    {
        private readonly PMFBYDbContext _db;
        public FarmerRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(Farmer farmer)
        {
            if (farmer.FarmerId == Guid.Empty) farmer.FarmerId = Guid.NewGuid();
            _db.Farmers.Add(farmer);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Farmer>> GetAllAsync()
        {
            return await _db.Farmers.AsNoTracking().Where(f => !f.IsDeleted).ToListAsync();
        }

        public async Task<Farmer?> GetByIdAsync(Guid id)
        {
            return await _db.Farmers.AsNoTracking().FirstOrDefaultAsync(f => f.FarmerId == id);
        }

        public async Task<Farmer?> GetByAadhaarAsync(string aadhaarNumber)
        {
            return await _db.Farmers.AsNoTracking().FirstOrDefaultAsync(f => f.AadhaarNumber == aadhaarNumber && !f.IsDeleted);
        }

        public async Task UpdateAsync(Farmer farmer)
        {
            _db.Farmers.Update(farmer);
            await _db.SaveChangesAsync();
        }
    }
}