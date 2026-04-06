namespace KVK.Api.Domain.Entities;

public class PropertyMedia : BaseEntity
{
    public Guid PropertyId { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool IsCover { get; set; }
    public int SortOrder { get; set; }

    public Property? Property { get; set; }
}
