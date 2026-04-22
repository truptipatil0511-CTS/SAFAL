using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IFarmRepository
    {
        Task<Farm?> GetByIdAsync(Guid id);
        Task<IEnumerable<Farm>> GetByFarmerIdAsync(Guid farmerId);
        Task AddAsync(Farm farm);
        Task UpdateAsync(Farm farm);
        Task DeleteAsync(Guid id);
    }
}