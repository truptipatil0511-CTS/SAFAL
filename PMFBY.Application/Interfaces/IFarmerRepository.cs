using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IFarmerRepository
    {
        Task<Farmer?> GetByIdAsync(Guid id);
        Task AddAsync(Farmer farmer);
        Task UpdateAsync(Farmer farmer);
        Task<IEnumerable<Farmer>> GetAllAsync();
        Task<Farmer?> GetByAadhaarAsync(string aadhaarNumber);
    }
}