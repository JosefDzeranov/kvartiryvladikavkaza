using KVK.Api.Domain.Enums;

namespace KVK.Api.Domain.Entities;

public class Deal : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid PropertyId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal CommissionAmount { get; set; }
    public DealStage Stage { get; set; } = DealStage.Lead;
    public DealStatus Status { get; set; } = DealStatus.Active;
    public DateTime? ClosedAtUtc { get; set; }

    public Client? Client { get; set; }
    public Property? Property { get; set; }
}
