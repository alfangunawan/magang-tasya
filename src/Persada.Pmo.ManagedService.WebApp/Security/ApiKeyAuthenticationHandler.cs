using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Persada.Pmo.ManagedService.WebApp.Security;


public sealed class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration)
    : AuthenticationHandler<AuthenticationSchemeOptions>(
        options,
        logger,
        encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Api-Key", out var apiKey))
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Missing API key."));
        }

        string? expectedApiKey =
            configuration["Authentication:ApiKey"];

        if (apiKey != expectedApiKey)
        {
            return Task.FromResult(
                AuthenticateResult.Fail("Invalid API key."));
        }

        Claim[] claims =
        [
            new(ClaimTypes.Name, "ApiClient")
        ];

        ClaimsIdentity identity =
            new(claims, Scheme.Name);

        ClaimsPrincipal principal =
            new(identity);

        AuthenticationTicket ticket =
            new(principal, Scheme.Name);

        return Task.FromResult(
            AuthenticateResult.Success(ticket));
    }
}