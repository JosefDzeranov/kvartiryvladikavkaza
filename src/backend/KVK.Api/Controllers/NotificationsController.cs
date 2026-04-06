using Microsoft.EntityFrameworkCore;
using KVK.Api.Data;

namespace KVK.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(AppDbContext db) : ControllerBase
{
    [HttpGet("events")]
    public async Task<ActionResult<object>> Events([FromQuery] bool onlyFailed = false)
    {
        var query = db.NotificationEvents
            .Include(x => x.Property)
            .Include(x => x.SavedSearch)
            .AsQueryable();

        if (onlyFailed)
        {
            query = query.Where(x => !x.IsSent);
        }

        var items = await query.OrderByDescending(x => x.CreatedAtUtc).Take(500).ToListAsync();
        return Ok(items);
    }
}
