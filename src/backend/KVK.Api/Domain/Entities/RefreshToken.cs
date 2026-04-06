namespace KVK.Api.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsRevoked { get; set; }

    public UserAccount? UserAccount { get; set; }
}
