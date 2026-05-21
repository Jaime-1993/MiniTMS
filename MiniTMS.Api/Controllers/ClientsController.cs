using Microsoft.AspNetCore.Mvc;            // para atributos como [ApiController], [Route], etc.
using Microsoft.EntityFrameworkCore;       // para métodos assíncronos como ToListAsync()
using MiniTMS.Api.Data;                    // para aceder ao ApplicationDbContext
using MiniTMS.Api.Models;                  // para a classe Client (entidade)
using MiniTMS.Api.DTOs;                    // para os DTOs ClientDto e CreateClientDto

namespace MiniTMS.Api.Controllers
{
    // Define a rota base: /api/clients
    [Route("api/[controller]")]
    [ApiController]                         // ativa comportamentos automáticos (validação, etc.)
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Construtor: recebe o DbContext por injeção de dependência
        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            // Busca todos os clientes da BD (sem as encomendas, só os clientes)
            var clients = await _context.Clients.ToListAsync();

            // Converte cada Client para ClientDto (só os campos que queremos expor)
            var clientDtos = clients.Select(c => new ClientDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address
            }).ToList();

            return Ok(clientDtos);   // retorna HTTP 200 com a lista em JSON
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDto>> GetClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound();   // HTTP 404

            var clientDto = new ClientDto
            {
                Id = client.Id,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Address = client.Address
            };

            return Ok(clientDto);
        }

        // POST: api/clients
        [HttpPost]
        public async Task<ActionResult<ClientDto>> CreateClient(CreateClientDto createDto)
        {
            // Cria um objeto Client a partir do DTO recebido
            var client = new Client
            {
                Name = createDto.Name,
                Email = createDto.Email,
                Phone = createDto.Phone,
                Address = createDto.Address
            };

            _context.Clients.Add(client);    // marca para inserção
            await _context.SaveChangesAsync(); // executa o INSERT no banco

            // Após guardar, o cliente tem um Id gerado automaticamente
            var clientDto = new ClientDto
            {
                Id = client.Id,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Address = client.Address
            };

            // Retorna HTTP 201 Created com a localização (api/clients/id) e o objeto
            return CreatedAtAction(nameof(GetClient), new { id = client.Id }, clientDto);
        }

        // PUT: api/clients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, CreateClientDto updateDto)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound();

            // Atualiza os campos
            client.Name = updateDto.Name;
            client.Email = updateDto.Email;
            client.Phone = updateDto.Phone;
            client.Address = updateDto.Address;

            await _context.SaveChangesAsync();   // executa UPDATE
            return NoContent();                  // HTTP 204 (sucesso sem conteúdo)
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound();

            _context.Clients.Remove(client);     // marca para remoção
            await _context.SaveChangesAsync();   // executa DELETE
            return NoContent();
        }
    }
}