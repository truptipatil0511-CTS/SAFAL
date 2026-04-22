using Microsoft.AspNetCore.Mvc;
using PMFBY.Application.Interfaces;
using PMFBY.Application.Services;
using PMFBY.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace PMFBY.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimsRepository _repo;
        private readonly IClaimsAnalysisService _ai;

        public ClaimsController(IClaimsRepository repo, IClaimsAnalysisService ai)
        {
            _repo = repo;
            _ai = ai;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Claim claim)
        {
            claim.ClaimId = Guid.NewGuid();
            await _repo.AddAsync(claim);
            return CreatedAtAction(nameof(Get), new { id = claim.ClaimId }, claim);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var claim = await _repo.GetByIdAsync(id);
            if (claim == null) return NotFound();
            return Ok(claim);
        }

        [HttpPost("analyze/{id}")]
        public async Task<IActionResult> Analyze(Guid id)
        {
            var claim = await _repo.GetByIdAsync(id);
            if (claim == null) return NotFound();

            var (severity, confidence, recommendation) = await _ai.AnalyzeAsync(claim);
            claim.SeverityScore = severity;
            claim.ConfidenceScore = confidence;
            claim.ClaimStatus = recommendation.Contains("Escalate") ? "Escalated" : "UnderReview";

            await _repo.UpdateAsync(claim);

            return Ok(new { severity, confidence, recommendation });
        }
    }
}