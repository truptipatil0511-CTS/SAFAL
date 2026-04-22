using PMFBY.Domain.Entities;
using System.Threading.Tasks;

namespace PMFBY.Application.Services
{
    public interface IClaimsAnalysisService
    {
        Task<(decimal severity, decimal confidence, string recommendation)> AnalyzeAsync(Claim claim);
    }
}