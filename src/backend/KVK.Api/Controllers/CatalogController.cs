using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Data;
using KVK.Api.Domain.Enums;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogController(AppDbContext db) : ControllerBase
{
    [HttpGet("properties")]
    public async Task<ActionResult<object>> GetProperties(
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] decimal? minArea,
        [FromQuery] decimal? maxArea,
        [FromQuery] string? district,
        [FromQuery] PropertyType? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Properties
            .Include(x => x.Media)
            .Where(x => x.IsPublished && x.Status == PropertyStatus.Available)
            .AsQueryable();

        if (minPrice.HasValue)
        {
            query = query.Where(x => x.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= maxPrice.Value);
        }

        if (minArea.HasValue)
        {
            query = query.Where(x => x.AreaSquareMeters >= minArea.Value);
        }

        if (maxArea.HasValue)
        {
            query = query.Where(x => x.AreaSquareMeters <= maxArea.Value);
        }

        if (!string.IsNullOrWhiteSpace(district))
        {
            district = district.Trim().ToLowerInvariant();
            query = query.Where(x => x.District.ToLower() == district);
        }

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Slug,
                x.Price,
                x.AreaSquareMeters,
                x.Rooms,
                x.District,
                x.Address,
                x.Latitude,
                x.Longitude,
                x.Type,
                Cover = x.Media.Where(m => m.IsCover).OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault()
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("properties/{slug}")]
    public async Task<ActionResult<object>> GetPropertyBySlug(string slug)
    {
        var property = await db.Properties
            .Include(x => x.Media)
            .Where(x => x.IsPublished && x.Status == PropertyStatus.Available && x.Slug == slug)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Description,
                x.Price,
                x.AreaSquareMeters,
                x.Rooms,
                x.District,
                x.Address,
                x.Latitude,
                x.Longitude,
                x.VirtualTourUrl,
                x.Type,
                Gallery = x.Media.OrderBy(m => m.SortOrder).Select(m => new { m.Url, m.IsCover })
            })
            .FirstOrDefaultAsync();

        return property is null ? NotFound() : Ok(property);
    }
}
