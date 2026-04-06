using Microsoft.EntityFrameworkCore;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;
using KVK.Api.Domain.Enums;

namespace KVK.Api.Services;

public class SavedSearchNotifier(IServiceProvider serviceProvider, ILogger<SavedSearchNotifier> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process saved-search notifications.");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private async Task ProcessAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var searches = await db.SavedSearches.Where(x => x.IsActive).ToListAsync(cancellationToken);
        if (searches.Count == 0)
        {
            return;
        }

        var newProperties = await db.Properties
            .Where(x => x.IsPublished && x.Status == PropertyStatus.Available && x.CreatedAtUtc >= DateTime.UtcNow.AddDays(-3))
            .Select(x => new { x.Id, x.Price, x.AreaSquareMeters, x.District, x.Type })
            .ToListAsync(cancellationToken);

        foreach (var search in searches)
        {
            var matched = newProperties.Where(p =>
                (!search.MinPrice.HasValue || p.Price >= search.MinPrice.Value) &&
                (!search.MaxPrice.HasValue || p.Price <= search.MaxPrice.Value) &&
                (!search.MinArea.HasValue || p.AreaSquareMeters >= search.MinArea.Value) &&
                (!search.MaxArea.HasValue || p.AreaSquareMeters <= search.MaxArea.Value) &&
                (string.IsNullOrWhiteSpace(search.District) || string.Equals(search.District, p.District, StringComparison.OrdinalIgnoreCase)) &&
                (!search.PropertyType.HasValue || search.PropertyType == p.Type));

            foreach (var property in matched)
            {
                var exists = await db.NotificationEvents
                    .AnyAsync(x => x.SavedSearchId == search.Id && x.PropertyId == property.Id, cancellationToken);

                if (!exists)
                {
                    db.NotificationEvents.Add(new NotificationEvent
                    {
                        SavedSearchId = search.Id,
                        PropertyId = property.Id,
                        Channel = "telegram",
                        IsSent = false,
                        Error = "Pending sender integration"
                    });
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
