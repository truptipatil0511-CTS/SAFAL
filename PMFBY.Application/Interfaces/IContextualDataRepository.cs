using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IContextualDataRepository
    {
        Task AddAsync(ContextualData data);
        Task<IEnumerable<ContextualData>> GetByClaimIdAsync(Guid claimId);
    }
}