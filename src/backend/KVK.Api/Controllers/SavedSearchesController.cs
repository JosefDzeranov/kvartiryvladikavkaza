using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/saved-searches")]
[Authorize]
public class SavedSearchesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SavedSearch>>> GetAll([FromQuery] Guid? clientId)
    {
        var query = db.SavedSearches.AsQueryable();
        if (clientId.HasValue)
        {
            query = query.Where(x => x.ClientId == clientId.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAtUtc).Take(500).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<SavedSearch>> Create(SavedSearchCreateRequest request)
    {
        if (!await db.Clients.AnyAsync(x => x.Id == request.ClientId))
        {
            return BadRequest("Client was not found.");
        }

        var entity = new SavedSearch
        {
            ClientId = request.ClientId,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            MinArea = request.MinArea,
            MaxArea = request.MaxArea,
            District = request.District,
            PropertyType = request.PropertyType,
            IsActive = true
        };

        db.SavedSearches.Add(entity);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = entity.Id }, entity);
    }
}
