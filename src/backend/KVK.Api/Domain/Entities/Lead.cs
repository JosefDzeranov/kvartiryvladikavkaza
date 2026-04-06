using KVK.Api.Domain.Enums;

namespace KVK.Api.Domain.Entities;

public class Lead : BaseEntity
{
    public LeadSource Source { get; set; } = LeadSource.Other;
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? InstagramUsername { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = "new";
    public string? AssignedAgentName { get; set; }
}
