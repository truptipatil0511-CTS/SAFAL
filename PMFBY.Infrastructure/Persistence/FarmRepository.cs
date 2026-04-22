using Microsoft.EntityFrameworkCore;
using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class FarmRepository : IFarmRepository
    {
        private readonly PMFBYDbContext _db;
        public FarmRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(Farm farm)
        {
            if (farm.FarmId == Guid.Empty) farm.FarmId = Guid.NewGuid();
            _db.Farms.Add(farm);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.Farms.FindAsync(id);
            if (entity != null)
            {
                _db.Farms.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Farm?> GetByIdAsync(Guid id)
        {
            return await _db.Farms.AsNoTracking().FirstOrDefaultAsync(f => f.FarmId == id);
        }

        public async Task<IEnumerable<Farm>> GetByFarmerIdAsync(Guid farmerId)
        {
            return await _db.Farms.AsNoTracking().Where(f => f.FarmerId == farmerId).ToListAsync();
        }

        public async Task UpdateAsync(Farm farm)
        {
            _db.Farms.Update(farm);
            await _db.SaveChangesAsync();
        }
    }
}
