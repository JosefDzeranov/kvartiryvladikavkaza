namespace KVK.Api.Contracts;

public record ClientCreateRequest(
    string FullName,
    string Phone,
    string? Telegram,
    string? WhatsApp,
    decimal? BudgetMin,
    decimal? BudgetMax,
    string? PreferredDistrict,
    string? Notes);

public record ClientUpdateRequest(
    string FullName,
    string Phone,
    string? Telegram,
    string? WhatsApp,
    decimal? BudgetMin,
    decimal? BudgetMax,
    string? PreferredDistrict,
    string? Notes);
