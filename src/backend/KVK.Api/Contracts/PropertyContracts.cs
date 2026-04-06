using KVK.Api.Domain.Enums;

namespace KVK.Api.Contracts;

public record PropertyCreateRequest(
    string Title,
    string Description,
    PropertyType Type,
    decimal Price,
    decimal AreaSquareMeters,
    int? Rooms,
    string District,
    string Address,
    double Latitude,
    double Longitude,
    string? VirtualTourUrl);

public record PropertyUpdateRequest(
    string Title,
    string Description,
    PropertyType Type,
    decimal Price,
    decimal AreaSquareMeters,
    int? Rooms,
    string District,
    string Address,
    double Latitude,
    double Longitude,
    string? VirtualTourUrl,
    bool IsPublished,
    PropertyStatus Status);

public record PropertyMediaRequest(string Url, bool IsCover, int SortOrder);
