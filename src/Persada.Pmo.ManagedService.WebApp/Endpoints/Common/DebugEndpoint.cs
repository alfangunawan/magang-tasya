using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.Common;

public sealed class DebugEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapGet("/api/debug", Debug);
    }

    internal IResult Debug()
    {
        return Results.Ok("There. It works. You happy now?");
    }
}