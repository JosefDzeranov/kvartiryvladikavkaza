using KVK.Api.Domain.Enums;

namespace KVK.Api.Domain.Entities;

public class Viewing : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid PropertyId { get; set; }
    public DateTime ScheduledAtUtc { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public ViewingResult Result { get; set; } = ViewingResult.Pending;
    public string? Notes { get; set; }

    public Client? Client { get; set; }
    public Property? Property { get; set; }
}
