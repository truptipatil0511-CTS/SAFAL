using Microsoft.AspNetCore.Mvc;
using PMFBY.Application.DTOs;
using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FarmsController : ControllerBase
    {
        private readonly IFarmRepository _farmRepo;
        private readonly IFarmerRepository _farmerRepo;

        public FarmsController(IFarmRepository farmRepo, IFarmerRepository farmerRepo)
        {
            _farmRepo = farmRepo;
            _farmerRepo = farmerRepo;
        }

        /// <summary>
        /// Add a single farm for a farmer.
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] FarmCreateDto dto)
        {
            if (dto == null) return BadRequest();

            var farmer = await _farmerRepo.GetByIdAsync(dto.FarmerId);
            if (farmer == null || farmer.IsDeleted) return NotFound(new { message = "Farmer not found." });

            var farm = new Farm
            {
                FarmId = Guid.NewGuid(),
                FarmerId = dto.FarmerId,
                SurveyNumber = dto.SurveyNumber,
                Address = dto.Address,
                AreaHectares = dto.AreaHectares,
                CropType = dto.CropType,
                CreatedAt = DateTime.UtcNow
            };

            await _farmRepo.AddAsync(farm);
            return CreatedAtAction(nameof(Get), new { id = farm.FarmId }, farm);
        }

        /// <summary>
        /// Add multiple farms for the same farmer in a single request.
        /// All farms in the payload must target the same FarmerId.
        /// </summary>
        [HttpPost("add/bulk")]
        public async Task<IActionResult> AddBulk([FromBody] IEnumerable<FarmCreateDto> dtos)
        {
            if (dtos == null) return BadRequest();
            var list = dtos.ToList();
            if (!list.Any()) return BadRequest(new { message = "No farms provided." });

            var distinctFarmerIds = list.Select(x => x.FarmerId).Distinct().ToList();
            if (distinctFarmerIds.Count != 1)
                return BadRequest(new { message = "All farms in a bulk request must belong to the same FarmerId." });

            var farmerId = distinctFarmerIds.Single();
            var farmer = await _farmerRepo.GetByIdAsync(farmerId);
            if (farmer == null || farmer.IsDeleted) return NotFound(new { message = "Farmer not found." });

            var created = new List<Farm>();
            foreach (var dto in list)
            {
                var farm = new Farm
                {
                    FarmId = Guid.NewGuid(),
                    FarmerId = dto.FarmerId,
                    SurveyNumber = dto.SurveyNumber,
                    Address = dto.Address,
                    AreaHectares = dto.AreaHectares,
                    CropType = dto.CropType,
                    CreatedAt = DateTime.UtcNow
                };

                await _farmRepo.AddAsync(farm);
                created.Add(farm);
            }

            return Created("api/farms/add/bulk", created);
        }

        /// <summary>
        /// Get farm by id.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var farm = await _farmRepo.GetByIdAsync(id);
            if (farm == null) return NotFound();
            return Ok(farm);
        }
    }
}