namespace KVK.Api.Domain.Entities;

public class Client : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Telegram { get; set; }
    public string? WhatsApp { get; set; }
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string? PreferredDistrict { get; set; }
    public string? Notes { get; set; }

    public ICollection<Viewing> Viewings { get; set; } = new List<Viewing>();
    public ICollection<Deal> Deals { get; set; } = new List<Deal>();
    public ICollection<SavedSearch> SavedSearches { get; set; } = new List<SavedSearch>();
}
