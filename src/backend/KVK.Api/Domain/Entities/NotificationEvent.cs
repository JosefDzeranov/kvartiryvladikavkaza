namespace KVK.Api.Domain.Entities;

public class NotificationEvent : BaseEntity
{
    public Guid SavedSearchId { get; set; }
    public Guid PropertyId { get; set; }
    public string Channel { get; set; } = "telegram";
    public bool IsSent { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public string? Error { get; set; }

    public SavedSearch? SavedSearch { get; set; }
    public Property? Property { get; set; }
}
