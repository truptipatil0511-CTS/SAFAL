using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMFBY.Application.Interfaces
{
    public interface IAIAnalysisRepository
    {
        Task AddAsync(AIAnalysisResult result);
        Task<IEnumerable<AIAnalysisResult>> GetByClaimIdAsync(Guid claimId);
    }
}