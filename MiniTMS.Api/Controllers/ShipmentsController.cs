using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniTMS.Api.Data;
using MiniTMS.Api.Models;
using MiniTMS.Api.DTOs;

namespace MiniTMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShipmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/shipments?status=Pending&clientId=1&from=2025-01-01&to=2025-12-31
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipmentDto>>> GetShipments(
            [FromQuery] ShipmentStatus? status,
            [FromQuery] int? clientId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            // Começa com todas as encomendas, incluindo os dados do cliente e transportadora (para obter os nomes)
            var query = _context.Shipments
                .Include(s => s.Client)
                .Include(s => s.Carrier)
                .AsQueryable();

            // Aplica filtros se existirem
            if (status.HasValue)
                query = query.Where(s => s.Status == status.Value);
            if (clientId.HasValue)
                query = query.Where(s => s.ClientId == clientId.Value);
            if (from.HasValue)
                query = query.Where(s => s.CreatedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(s => s.CreatedAt <= to.Value);

            // Executa a consulta e converte para DTO
            var shipments = await query.Select(s => new ShipmentDto
            {
                Id = s.Id,
                ClientId = s.ClientId,
                ClientName = s.Client.Name,
                CarrierId = s.CarrierId,
                CarrierName = s.Carrier != null ? s.Carrier.Name : null,
                Origin = s.Origin,
                Destination = s.Destination,
                WeightKg = s.WeightKg,
                Value = s.Value,
                Status = s.Status.ToString(),
                CreatedAt = s.CreatedAt,
                DeliveredAt = s.DeliveredAt
            }).ToListAsync();

            return Ok(shipments);
        }

        // GET: api/shipments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShipmentDto>> GetShipment(int id)
        {
            var shipment = await _context.Shipments
                .Include(s => s.Client)
                .Include(s => s.Carrier)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shipment == null)
                return NotFound();

            var dto = new ShipmentDto
            {
                Id = shipment.Id,
                ClientId = shipment.ClientId,
                ClientName = shipment.Client.Name,
                CarrierId = shipment.CarrierId,
                CarrierName = shipment.Carrier?.Name,
                Origin = shipment.Origin,
                Destination = shipment.Destination,
                WeightKg = shipment.WeightKg,
                Value = shipment.Value,
                Status = shipment.Status.ToString(),
                CreatedAt = shipment.CreatedAt,
                DeliveredAt = shipment.DeliveredAt
            };
            return Ok(dto);
        }

        // POST: api/shipments
        [HttpPost]
        public async Task<ActionResult<ShipmentDto>> CreateShipment(CreateShipmentDto createDto)
        {
            // Verifica se o cliente existe
            var client = await _context.Clients.FindAsync(createDto.ClientId);
            if (client == null)
                return BadRequest("Cliente não encontrado.");

            var shipment = new Shipment
            {
                ClientId = createDto.ClientId,
                Origin = createDto.Origin,
                Destination = createDto.Destination,
                WeightKg = createDto.WeightKg,
                Value = createDto.Value,
                Status = ShipmentStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                DeliveredAt = null
            };

            _context.Shipments.Add(shipment);
            await _context.SaveChangesAsync();

            // Recarrega a encomenda com os relacionamentos para retornar o DTO completo
            var saved = await _context.Shipments
                .Include(s => s.Client)
                .Include(s => s.Carrier)
                .FirstAsync(s => s.Id == shipment.Id);

            var dto = new ShipmentDto
            {
                Id = saved.Id,
                ClientId = saved.ClientId,
                ClientName = saved.Client.Name,
                CarrierId = saved.CarrierId,
                CarrierName = saved.Carrier?.Name,
                Origin = saved.Origin,
                Destination = saved.Destination,
                WeightKg = saved.WeightKg,
                Value = saved.Value,
                Status = saved.Status.ToString(),
                CreatedAt = saved.CreatedAt,
                DeliveredAt = saved.DeliveredAt
            };

            return CreatedAtAction(nameof(GetShipment), new { id = saved.Id }, dto);
        }

        // PUT: api/shipments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShipment(int id, UpdateShipmentDto updateDto)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null)
                return NotFound();

            // Atualiza o status se foi fornecido e é um valor válido
            if (!string.IsNullOrEmpty(updateDto.Status))
            {
                if (Enum.TryParse<ShipmentStatus>(updateDto.Status, true, out var newStatus))
                {
                    shipment.Status = newStatus;

                    // Se o novo status for "Delivered", preenche a data de entrega
                    if (newStatus == ShipmentStatus.Delivered && shipment.DeliveredAt == null)
                        shipment.DeliveredAt = DateTime.UtcNow;
                    // Se voltar atrás (ex: de Delivered para InTransit), opcionalmente podes limpar DeliveredAt
                    else if (newStatus != ShipmentStatus.Delivered)
                        shipment.DeliveredAt = null;
                }
                else
                {
                    return BadRequest("Status inválido. Use Pending, InTransit ou Delivered.");
                }
            }

            // Atualiza a transportadora se foi fornecida
            if (updateDto.CarrierId.HasValue)
            {
                // Verifica se a transportadora existe
                var carrier = await _context.Carriers.FindAsync(updateDto.CarrierId.Value);
                if (carrier == null)
                    return BadRequest("Transportadora não encontrada.");

                shipment.CarrierId = updateDto.CarrierId.Value;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/shipments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShipment(int id)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null)
                return NotFound();

            _context.Shipments.Remove(shipment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}