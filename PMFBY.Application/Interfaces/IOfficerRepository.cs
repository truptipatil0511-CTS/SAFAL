using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IOfficerRepository
    {
        Task<Officer?> GetByIdAsync(Guid id);
        Task AddAsync(Officer officer);
        Task<IEnumerable<Officer>> GetAllAsync();
    }
}