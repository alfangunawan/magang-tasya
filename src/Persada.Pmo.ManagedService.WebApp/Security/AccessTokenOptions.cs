namespace Persada.Pmo.ManagedService.WebApp.Security;

public sealed class AccessTokenOptions
{
    public const string SectionName = "AccessToken";

    public string SecretKey { get; init; } = default!;
    public string Issuer { get; init; } = default!;
    public string Audience { get; init; } = default!;
    public TimeSpan Expiry { get; init; }
}