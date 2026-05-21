using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniTMS.Api.Data;
using MiniTMS.Api.DTOs;
using MiniTMS.Api.Models;

namespace MiniTMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/dashboard/summary
        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
        {
            var summary = new DashboardSummaryDto
            {
                Pending = await _context.Shipments.CountAsync(s => s.Status == ShipmentStatus.Pending),
                InTransit = await _context.Shipments.CountAsync(s => s.Status == ShipmentStatus.InTransit),
                Delivered = await _context.Shipments.CountAsync(s => s.Status == ShipmentStatus.Delivered)
            };

            return Ok(summary);
        }
    }
}