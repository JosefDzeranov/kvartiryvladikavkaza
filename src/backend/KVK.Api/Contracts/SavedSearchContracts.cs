using KVK.Api.Domain.Enums;

namespace KVK.Api.Contracts;

public record SavedSearchCreateRequest(
    Guid ClientId,
    decimal? MinPrice,
    decimal? MaxPrice,
    decimal? MinArea,
    decimal? MaxArea,
    string? District,
    PropertyType? PropertyType);
