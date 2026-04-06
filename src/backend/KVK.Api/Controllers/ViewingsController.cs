using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/viewings")]
[Authorize]
public class ViewingsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Viewing>>> GetAll([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc)
    {
        var query = db.Viewings
            .Include(x => x.Client)
            .Include(x => x.Property)
            .AsQueryable();

        if (fromUtc.HasValue)
        {
            query = query.Where(x => x.ScheduledAtUtc >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(x => x.ScheduledAtUtc <= toUtc.Value);
        }

        return await query.OrderBy(x => x.ScheduledAtUtc).Take(500).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Viewing>> Create(ViewingCreateRequest request)
    {
        var clientExists = await db.Clients.AnyAsync(x => x.Id == request.ClientId);
        var propertyExists = await db.Properties.AnyAsync(x => x.Id == request.PropertyId);

        if (!clientExists || !propertyExists)
        {
            return BadRequest("Client or property was not found.");
        }

        var viewing = new Viewing
        {
            ClientId = request.ClientId,
            PropertyId = request.PropertyId,
            ScheduledAtUtc = request.ScheduledAtUtc,
            AgentName = request.AgentName,
            Notes = request.Notes
        };

        db.Viewings.Add(viewing);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = viewing.Id }, viewing);
    }

    [HttpPatch("{id:guid}/result")]
    public async Task<ActionResult<Viewing>> UpdateResult(Guid id, ViewingUpdateResultRequest request)
    {
        var viewing = await db.Viewings.FirstOrDefaultAsync(x => x.Id == id);
        if (viewing is null)
        {
            return NotFound();
        }

        viewing.Result = request.Result;
        viewing.Notes = request.Notes;
        await db.SaveChangesAsync();

        return viewing;
    }
}
