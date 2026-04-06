using KVK.Api.Domain.Enums;

namespace KVK.Api.Contracts;

public record ViewingCreateRequest(
    Guid ClientId,
    Guid PropertyId,
    DateTime ScheduledAtUtc,
    string AgentName,
    string? Notes);

public record ViewingUpdateResultRequest(ViewingResult Result, string? Notes);
