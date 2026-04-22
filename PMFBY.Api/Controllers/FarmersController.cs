using Microsoft.AspNetCore.Mvc;
using PMFBY.Application.DTOs;
using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace PMFBY.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FarmersController : ControllerBase
    {
        private readonly IFarmerRepository _repo;

        public FarmersController(IFarmerRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] FarmerDto dto)
        {
            // Aadhaar uniqueness check
            if (!string.IsNullOrWhiteSpace(dto.AadhaarNumber))
            {
                var existing = await _repo.GetByAadhaarAsync(dto.AadhaarNumber);
                if (existing != null) return Conflict(new { message = "A farmer with same AadhaarNumber already exists." });
            }

            var farmer = new Farmer
            {
                FarmerId = Guid.NewGuid(),
                Name = dto.Name,
                MobileNumber = dto.MobileNumber,
                AadhaarNumber = dto.AadhaarNumber,
                Address = dto.Address,
                District = dto.District,
                State = dto.State,
                CreatedDate = DateTime.UtcNow
            };

            await _repo.AddAsync(farmer);
            return CreatedAtAction(nameof(Get), new { id = farmer.FarmerId }, farmer);
        }
        [HttpGet]
        [HttpGet("{id?}")]
        public async Task<IActionResult> Get(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                var farmers = await _repo.GetAllAsync();
                return Ok(farmers);
            }

            var farmerId = id.Value;
            var farmer = await _repo.GetByIdAsync(farmerId);
            if (farmer == null || farmer.IsDeleted) return NotFound();

            return Ok(farmer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] FarmerDto dto)
        {
            var farmer = await _repo.GetByIdAsync(id);
            if (farmer == null || farmer.IsDeleted) return NotFound();

            // Aadhaar uniqueness check if changed
            if (!string.IsNullOrWhiteSpace(dto.AadhaarNumber) && dto.AadhaarNumber != farmer.AadhaarNumber)
            {
                var existing = await _repo.GetByAadhaarAsync(dto.AadhaarNumber);
                if (existing != null) return Conflict(new { message = "A farmer with same AadhaarNumber already exists." });
            }

            farmer.Name = dto.Name;
            farmer.MobileNumber = dto.MobileNumber;
            farmer.AadhaarNumber = dto.AadhaarNumber;
            farmer.Address = dto.Address;
            farmer.District = dto.District;
            farmer.State = dto.State;

            await _repo.UpdateAsync(farmer);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            var farmer = await _repo.GetByIdAsync(id);
            if (farmer == null || farmer.IsDeleted) return NotFound();

            farmer.IsDeleted = true;
            farmer.DeletedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(farmer);
            return NoContent();
        }
    }
}
