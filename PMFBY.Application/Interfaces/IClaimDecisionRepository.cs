using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IClaimDecisionRepository
    {
        Task AddAsync(ClaimDecision decision);
        Task<IEnumerable<ClaimDecision>> GetByClaimIdAsync(Guid claimId);
    }
}