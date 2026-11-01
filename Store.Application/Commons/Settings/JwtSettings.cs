namespace Store.Application.Commons.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int AccesTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDayes { get; set; } = 7;

}
