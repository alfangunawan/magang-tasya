using AliasTopan.EitherPattern;
using Microsoft.AspNetCore.Mvc;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Contracts.Login;
using Persada.Pmo.ManagedService.WebApp.Interfaces;
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.Identity;

public sealed class IdentityEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.Identity.Login, LoginAsync);

        app.MapPost(ApiEndpoints.IdentityV2.Login, LoginAsync)
            .RequireAuthorization("ApiKey");
    }

    internal static async Task<IResult> LoginAsync([FromBody] LoginRequest request,
        [FromServices] IConfiguration configuration,
        [FromServices] Authenticator authenticator)
    {
        string rawExpiry = configuration["AccessToken:Expiry"]
            ?? throw new InvalidOperationException("AccessToken:Expiry is missing");

        if (!TimeSpan.TryParse(rawExpiry, out TimeSpan expiry))
            throw new InvalidOperationException("Invalid TimeSpan format");

        Either<IError, string> result = await authenticator.LoginAsync(
            email: request.Email,
            password: request.Password);

        return result.Match(
            onSuccess: accessToken =>
            {
                LoginResponse response = new LoginResponse(accessToken);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.Unauthorized();
            });
    }
}