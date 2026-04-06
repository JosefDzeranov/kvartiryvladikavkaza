using KVK.Api.Domain.Enums;

namespace KVK.Api.Contracts;

public record DealCreateRequest(
    Guid ClientId,
    Guid PropertyId,
    string AgentName,
    decimal Amount,
    decimal CommissionAmount);

public record DealUpdateStageRequest(DealStage Stage, DealStatus Status);
