using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/clients")]
[Authorize]
public class ClientsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetAll([FromQuery] string? search)
    {
        var query = db.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.FullName.ToLower().Contains(search) || x.Phone.Contains(search));
        }

        var clients = await query.OrderByDescending(x => x.CreatedAtUtc).Take(200).ToListAsync();
        return clients;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Client>> GetById(Guid id)
    {
        var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == id);
        return client is null ? NotFound() : client;
    }

    [HttpPost]
    public async Task<ActionResult<Client>> Create(ClientCreateRequest request)
    {
        var client = new Client
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Telegram = request.Telegram,
            WhatsApp = request.WhatsApp,
            BudgetMin = request.BudgetMin,
            BudgetMax = request.BudgetMax,
            PreferredDistrict = request.PreferredDistrict,
            Notes = request.Notes
        };

        db.Clients.Add(client);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Client>> Update(Guid id, ClientUpdateRequest request)
    {
        var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == id);
        if (client is null)
        {
            return NotFound();
        }

        client.FullName = request.FullName;
        client.Phone = request.Phone;
        client.Telegram = request.Telegram;
        client.WhatsApp = request.WhatsApp;
        client.BudgetMin = request.BudgetMin;
        client.BudgetMax = request.BudgetMax;
        client.PreferredDistrict = request.PreferredDistrict;
        client.Notes = request.Notes;

        await db.SaveChangesAsync();
        return client;
    }
}
