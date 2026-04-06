using KVK.Api.Domain.Enums;

namespace KVK.Api.Domain.Entities;

public class SavedSearch : BaseEntity
{
    public Guid ClientId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinArea { get; set; }
    public decimal? MaxArea { get; set; }
    public string? District { get; set; }
    public PropertyType? PropertyType { get; set; }
    public bool IsActive { get; set; } = true;

    public Client? Client { get; set; }
}
