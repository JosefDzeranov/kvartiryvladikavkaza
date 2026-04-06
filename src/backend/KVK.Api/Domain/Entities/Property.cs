using KVK.Api.Domain.Enums;

namespace KVK.Api.Domain.Entities;

public class Property : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PropertyType Type { get; set; } = PropertyType.Apartment;
    public PropertyStatus Status { get; set; } = PropertyStatus.Draft;
    public decimal Price { get; set; }
    public decimal AreaSquareMeters { get; set; }
    public int? Rooms { get; set; }
    public string District { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsPublished { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string? VirtualTourUrl { get; set; }

    public ICollection<PropertyMedia> Media { get; set; } = new List<PropertyMedia>();
    public ICollection<Viewing> Viewings { get; set; } = new List<Viewing>();
    public ICollection<Deal> Deals { get; set; } = new List<Deal>();
}
