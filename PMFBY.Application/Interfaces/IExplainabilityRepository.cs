using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IExplainabilityRepository
    {
        Task AddAsync(ExplainabilityNarrative narrative);
        Task<IEnumerable<ExplainabilityNarrative>> GetByClaimIdAsync(Guid claimId);
    }
}