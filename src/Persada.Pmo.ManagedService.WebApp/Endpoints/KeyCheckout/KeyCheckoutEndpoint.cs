using AliasTopan.EitherPattern;
using Microsoft.AspNetCore.Mvc;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetKeyCheckoutByFmId;
using Persada.Pmo.ManagedService.WebApp.Contracts.OnKeyCheckout;
using Persada.Pmo.ManagedService.WebApp.Contracts.OnKeyReturn;
using Persada.Pmo.ManagedService.WebApp.Contracts.OnRejectCheckout;
using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.KeyCheckout;

public sealed class KeyCheckoutEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.KeyCheckout.GetKeyCheckoutByFmId, GetKeyCheckoutByFmIdAsync);
        app.MapPost(ApiEndpoints.KeyCheckout.OnKeyCheckout, OnKeyCheckoutAsync);
        app.MapPost(ApiEndpoints.KeyCheckout.OnKeyReturn, OnKeyReturnAsync);
        app.MapPost(ApiEndpoints.KeyCheckout.OnRejectCheckout, OnRejectCheckoutAsync);

        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.KeyCheckoutV2.GetKeyCheckoutByFmId, GetKeyCheckoutByFmIdAsync);
        v2.MapPost(ApiEndpoints.KeyCheckoutV2.OnKeyCheckout, OnKeyCheckoutAsync);
        v2.MapPost(ApiEndpoints.KeyCheckoutV2.OnKeyReturn, OnKeyReturnAsync);
        v2.MapPost(ApiEndpoints.KeyCheckoutV2.OnRejectCheckout, OnRejectCheckoutAsync);
    }

    internal static async Task<IResult> GetKeyCheckoutByFmIdAsync([FromBody] GetKeyCheckoutByFmIdRequest request,
        [FromServices] SiteKeyCheckoutHandler keyCheckoutHandler)
    {
        Either<IError, IReadOnlyList<SiteKeyCheckoutDetailDto>> result = await keyCheckoutHandler
            .GetSiteKeyCheckoutDetailsByFmIdAsync(request.FmId);

        return result.Match(
            onSuccess: checkouts =>
            {
                var response = new GetKeyCheckoutByFmIdResponse(checkouts);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> OnKeyCheckoutAsync([FromBody] OnKeyCheckoutRequest request,
        [FromServices] SiteKeyCheckoutHandler keyCheckoutHandler)
    {
        Either<IError, Success> result = await keyCheckoutHandler
            .UpdateOnKeyCheckedOutAsync(
                request.KeyCheckoutId,
                request.CheckoutDetail);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new OnKeyCheckoutResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> OnKeyReturnAsync([FromBody] OnKeyReturnRequest request,
        [FromServices] SiteKeyCheckoutHandler keyCheckoutHandler)
    {
        Either<IError, Success> result = await keyCheckoutHandler
            .UpdateOnKeyReturnedAsync(
                request.KeyCheckoutId,
                request.ReturnDetail);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new OnKeyCheckoutResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> OnRejectCheckoutAsync([FromBody] OnRejectCheckoutRequest request,
        [FromServices] SiteKeyCheckoutHandler keyCheckoutHandler)
    {
        Either<IError, Success> result = await keyCheckoutHandler
            .UpdateOnCheckoutRejectedAsync(request.KeyCheckoutId);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new OnRejectCheckoutResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}