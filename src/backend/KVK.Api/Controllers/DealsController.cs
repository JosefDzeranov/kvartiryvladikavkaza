using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;
using KVK.Api.Domain.Enums;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/deals")]
[Authorize]
public class DealsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Deal>>> GetAll([FromQuery] DealStatus? status)
    {
        var query = db.Deals
            .Include(x => x.Client)
            .Include(x => x.Property)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAtUtc).Take(500).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Deal>> Create(DealCreateRequest request)
    {
        var clientExists = await db.Clients.AnyAsync(x => x.Id == request.ClientId);
        var propertyExists = await db.Properties.AnyAsync(x => x.Id == request.PropertyId);

        if (!clientExists || !propertyExists)
        {
            return BadRequest("Client or property was not found.");
        }

        var deal = new Deal
        {
            ClientId = request.ClientId,
            PropertyId = request.PropertyId,
            AgentName = request.AgentName,
            Amount = request.Amount,
            CommissionAmount = request.CommissionAmount,
            Stage = DealStage.Lead,
            Status = DealStatus.Active
        };

        db.Deals.Add(deal);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = deal.Id }, deal);
    }

    [HttpPatch("{id:guid}/stage")]
    public async Task<ActionResult<Deal>> UpdateStage(Guid id, DealUpdateStageRequest request)
    {
        var deal = await db.Deals.FirstOrDefaultAsync(x => x.Id == id);
        if (deal is null)
        {
            return NotFound();
        }

        deal.Stage = request.Stage;
        deal.Status = request.Status;

        if (request.Status == DealStatus.Won)
        {
            deal.ClosedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return deal;
    }
}
