using AliasTopan.EitherPattern;
using Microsoft.AspNetCore.Mvc;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSmartLockTokenCheckoutsByEmail;
using Persada.Pmo.ManagedService.WebApp.Contracts.SubmitSmartlockTokenCheckout;
using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.SmartLockTokenCheckout;

public sealed class SmartLockTokenCheckoutEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.SmartlockTokenCheckout.SubmitSmartlockTokenCheckout, SubmitPermitRequestAsync);
        app.MapPost(ApiEndpoints.SmartlockTokenCheckout.GetSmartLockTokenCheckoutsByEmail, GetSmartLockTokenCheckoutsByEmailAsync);
    
        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.SmartlockTokenCheckoutV2.SubmitSmartlockTokenCheckout, SubmitPermitRequestAsync);
        v2.MapPost(ApiEndpoints.SmartlockTokenCheckoutV2.GetSmartLockTokenCheckoutsByEmail, GetSmartLockTokenCheckoutsByEmailAsync);
    }

    internal static async Task<IResult> SubmitPermitRequestAsync([FromBody] SubmitSmartlockTokenCheckoutRequest request,
        [FromServices] SiteSmartLockTokenCheckoutHandler siteSmartLockTokenCheckoutHandler)
    {
        SiteSmartLockTokenCheckout smartLockTokenCheckout = new SiteSmartLockTokenCheckout
        {
            PermitId = request.PermitId,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            CompanyName = request.CompanyName,
            Email = request.Email,
            KtpPhoto = request.KtpPhoto,
            Nik = request.Nik,
            OnSiteSelfiePhoto = request.OnSiteSelfiePhoto,
            PurposeVisit = request.PurposeVisit,
            SiteId = request.SiteId,
        };

        Either<IError, SiteSmartLockTokenCheckout> result = await siteSmartLockTokenCheckoutHandler
            .AddSiteTokenCheckoutAsync(smartLockTokenCheckout);

        return result.Match(
            onSuccess: checkout =>
            {
                var response = new SubmitSmartlockTokenCheckoutResponse(checkout);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetSmartLockTokenCheckoutsByEmailAsync([FromBody] GetSmartLockTokenCheckoutsByEmailRequest request,
        [FromServices] SiteSmartLockTokenCheckoutHandler siteSmartLockTokenCheckoutHandler)
    {
        Either<IError, IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto>> result = await siteSmartLockTokenCheckoutHandler
            .GetSmartLockTokenCheckoutsByEmailAsync(request.RequesterEmail);

        return result.Match(
            onSuccess: checkout =>
            {
                var response = new GetSmartLockTokenCheckoutsByEmailResponse(checkout);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}