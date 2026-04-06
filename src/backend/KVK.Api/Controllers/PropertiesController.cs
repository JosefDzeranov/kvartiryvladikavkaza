using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;
using KVK.Api.Domain.Enums;
using KVK.Api.Helpers;
using KVK.Api.Services;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/properties")]
[Authorize]
public class PropertiesController(AppDbContext db, IStorageService storageService) : ControllerBase
{
    private static readonly HashSet<string> AllowedMimeTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif"
    ];

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Property>>> GetAll([FromQuery] PropertyStatus? status)
    {
        var query = db.Properties
            .Include(x => x.Media)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(500)
            .ToListAsync();

        return items;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Property>> GetById(Guid id)
    {
        var property = await db.Properties
            .Include(x => x.Media)
            .FirstOrDefaultAsync(x => x.Id == id);

        return property is null ? NotFound() : property;
    }

    [HttpPost]
    public async Task<ActionResult<Property>> Create(PropertyCreateRequest request)
    {
        var baseSlug = SlugHelper.Generate(request.Title);
        var slug = baseSlug;
        var counter = 1;
        while (await db.Properties.AnyAsync(x => x.Slug == slug))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        var property = new Property
        {
            Title = request.Title,
            Description = request.Description,
            Type = request.Type,
            Price = request.Price,
            AreaSquareMeters = request.AreaSquareMeters,
            Rooms = request.Rooms,
            District = request.District,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            VirtualTourUrl = request.VirtualTourUrl,
            Slug = slug,
            Status = PropertyStatus.Draft,
            IsPublished = false
        };

        db.Properties.Add(property);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = property.Id }, property);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Property>> Update(Guid id, PropertyUpdateRequest request)
    {
        var property = await db.Properties.FirstOrDefaultAsync(x => x.Id == id);
        if (property is null)
        {
            return NotFound();
        }

        property.Title = request.Title;
        property.Description = request.Description;
        property.Type = request.Type;
        property.Price = request.Price;
        property.AreaSquareMeters = request.AreaSquareMeters;
        property.Rooms = request.Rooms;
        property.District = request.District;
        property.Address = request.Address;
        property.Latitude = request.Latitude;
        property.Longitude = request.Longitude;
        property.VirtualTourUrl = request.VirtualTourUrl;
        property.IsPublished = request.IsPublished;
        property.Status = request.Status;

        await db.SaveChangesAsync();
        return property;
    }

    [HttpPost("{id:guid}/media")]
    public async Task<ActionResult<object>> AddMedia(Guid id, PropertyMediaRequest request)
    {
        var property = await db.Properties.FirstOrDefaultAsync(x => x.Id == id);
        if (property is null)
        {
            return NotFound();
        }

        if (request.IsCover)
        {
            var existingCover = await db.PropertyMedia.Where(x => x.PropertyId == id && x.IsCover).ToListAsync();
            foreach (var media in existingCover)
            {
                media.IsCover = false;
            }
        }

        var mediaItem = new PropertyMedia
        {
            PropertyId = id,
            Url = request.Url,
            IsCover = request.IsCover,
            SortOrder = request.SortOrder
        };

        db.PropertyMedia.Add(mediaItem);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id }, ToMediaResponse(mediaItem));
    }

    [HttpPost("{id:guid}/media/upload")]
    [RequestSizeLimit(30_000_000)]
    public async Task<ActionResult<object>> UploadMedia(Guid id, [FromForm] PropertyMediaUploadRequest request, CancellationToken cancellationToken)
    {
        var property = await db.Properties.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (property is null)
        {
            return NotFound();
        }

        if (request.File.Length <= 0)
        {
            return BadRequest("Uploaded file is empty.");
        }

        if (request.File.Length > 25_000_000)
        {
            return BadRequest("Maximum file size is 25 MB.");
        }

        if (!AllowedMimeTypes.Contains(request.File.ContentType.ToLowerInvariant()))
        {
            return BadRequest("Unsupported media type. Allowed: jpeg, png, webp, gif.");
        }

        if (request.IsCover)
        {
            var existingCover = await db.PropertyMedia
                .Where(x => x.PropertyId == id && x.IsCover)
                .ToListAsync(cancellationToken);

            foreach (var media in existingCover)
            {
                media.IsCover = false;
            }
        }

        var url = await storageService.UploadPropertyMediaAsync(request.File, cancellationToken);

        var mediaItem = new PropertyMedia
        {
            PropertyId = id,
            Url = url,
            IsCover = request.IsCover,
            SortOrder = request.SortOrder
        };

        db.PropertyMedia.Add(mediaItem);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, ToMediaResponse(mediaItem));
    }

    private static object ToMediaResponse(PropertyMedia mediaItem)
    {
        return new
        {
            mediaItem.Id,
            mediaItem.PropertyId,
            mediaItem.Url,
            mediaItem.IsCover,
            mediaItem.SortOrder,
            mediaItem.CreatedAtUtc
        };
    }
}
