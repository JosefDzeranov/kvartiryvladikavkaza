using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Data;
using KVK.Api.Domain.Enums;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize(Roles = "Admin,Manager")]
public class AnalyticsController(AppDbContext db) : ControllerBase
{
    [HttpGet("sales")]
    public async Task<ActionResult<object>> GetSales([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc)
    {
        var query = db.Deals.AsQueryable();

        if (fromUtc.HasValue)
        {
            query = query.Where(x => x.CreatedAtUtc >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(x => x.CreatedAtUtc <= toUtc.Value);
        }

        var totalDeals = await query.CountAsync();
        var wonDeals = await query.CountAsync(x => x.Status == DealStatus.Won);
        var totalAmount = await query.Where(x => x.Status == DealStatus.Won).SumAsync(x => (decimal?)x.Amount) ?? 0;

        return Ok(new
        {
            totalDeals,
            wonDeals,
            conversion = totalDeals == 0 ? 0 : Math.Round((decimal)wonDeals / totalDeals * 100, 2),
            totalAmount
        });
    }

    [HttpGet("commissions")]
    public async Task<ActionResult<object>> GetCommissions([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc)
    {
        var query = db.Deals.Where(x => x.Status == DealStatus.Won).AsQueryable();

        if (fromUtc.HasValue)
        {
            query = query.Where(x => x.ClosedAtUtc >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(x => x.ClosedAtUtc <= toUtc.Value);
        }

        var byAgent = await query
            .GroupBy(x => x.AgentName)
            .Select(x => new
            {
                Agent = x.Key,
                Deals = x.Count(),
                Commission = x.Sum(i => i.CommissionAmount)
            })
            .OrderByDescending(x => x.Commission)
            .ToListAsync();

        return Ok(byAgent);
    }
}
