using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniTMS.Api.Data;
using MiniTMS.Api.Models;
using MiniTMS.Api.DTOs;

namespace MiniTMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarriersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CarriersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/carriers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarrierDto>>> GetCarriers()
        {
            var carriers = await _context.Carriers.ToListAsync();

            var carrierDtos = carriers.Select(c => new CarrierDto
            {
                Id = c.Id,
                Name = c.Name,
                VehiclePlate = c.VehiclePlate,
                MaxWeightKg = c.MaxWeightKg
            }).ToList();

            return Ok(carrierDtos);
        }

        // GET: api/carriers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CarrierDto>> GetCarrier(int id)
        {
            var carrier = await _context.Carriers.FindAsync(id);
            if (carrier == null)
                return NotFound();

            var carrierDto = new CarrierDto
            {
                Id = carrier.Id,
                Name = carrier.Name,
                VehiclePlate = carrier.VehiclePlate,
                MaxWeightKg = carrier.MaxWeightKg
            };
            return Ok(carrierDto);
        }

        // POST: api/carriers
        [HttpPost]
        public async Task<ActionResult<CarrierDto>> CreateCarrier(CreateCarrierDto createDto)
        {
            var carrier = new Carrier
            {
                Name = createDto.Name,
                VehiclePlate = createDto.VehiclePlate,
                MaxWeightKg = createDto.MaxWeightKg
            };

            _context.Carriers.Add(carrier);
            await _context.SaveChangesAsync();

            var carrierDto = new CarrierDto
            {
                Id = carrier.Id,
                Name = carrier.Name,
                VehiclePlate = carrier.VehiclePlate,
                MaxWeightKg = carrier.MaxWeightKg
            };

            return CreatedAtAction(nameof(GetCarrier), new { id = carrier.Id }, carrierDto);
        }

        // PUT: api/carriers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCarrier(int id, CreateCarrierDto updateDto)
        {
            var carrier = await _context.Carriers.FindAsync(id);
            if (carrier == null)
                return NotFound();

            carrier.Name = updateDto.Name;
            carrier.VehiclePlate = updateDto.VehiclePlate;
            carrier.MaxWeightKg = updateDto.MaxWeightKg;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/carriers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarrier(int id)
        {
            var carrier = await _context.Carriers.FindAsync(id);
            if (carrier == null)
                return NotFound();

            _context.Carriers.Remove(carrier);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}