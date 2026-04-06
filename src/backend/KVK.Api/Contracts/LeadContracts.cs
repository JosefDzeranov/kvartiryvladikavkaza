using KVK.Api.Domain.Enums;

namespace KVK.Api.Contracts;

public record InstagramLeadRequest(
    string ContactName,
    string Phone,
    string? InstagramUsername,
    string? Message,
    LeadSource Source = LeadSource.Instagram);
