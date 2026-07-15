using Microsoft.AspNetCore.Mvc;
using Persada.Pmo.ManagedService.WebApp.Interfaces;
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.Common;

public record SetTokenRequest(string AccessToken);

public sealed class HttpCookieEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost("/auth/remember-me", SetToken)
            .AllowAnonymous();

        app.MapGet("/logout", Logout);
    }

    internal IResult SetToken([FromBody] SetTokenRequest request,
        [FromServices] CookieStorage cookieStorage)
    {
        if (request.AccessToken is null)
            return Results.Unauthorized();

        cookieStorage.SetToken(request.AccessToken);

        return Results.Ok(request.AccessToken);
    }

    internal IResult Logout([FromServices] CookieStorage cookieStorage)
    {
        cookieStorage.DeleteToken();
        return Results.Redirect("/");
    }
}
