namespace KVK.Api.Configuration;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "kvk-api";
    public string Audience { get; set; } = "kvk-web";
    public string Key { get; set; } = "CHANGE_ME_SUPER_SECRET_KEY_64_CHARS_MINIMUM";
    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 14;
}
