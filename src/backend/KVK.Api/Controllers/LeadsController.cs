using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Data;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/leads")]
[Authorize]
public class LeadsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<object>> GetAll([FromQuery] string? status)
    {
        var query = db.Leads.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var leads = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(500)
            .ToListAsync();

        return Ok(leads);
    }
}
