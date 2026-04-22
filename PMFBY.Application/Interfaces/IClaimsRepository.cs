using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IClaimsRepository
    {
        Task<Claim?> GetByIdAsync(Guid id);
        Task<IEnumerable<Claim>> GetPendingAsync();
        Task AddAsync(Claim claim);
        Task UpdateAsync(Claim claim);
    }
}