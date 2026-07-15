using Microsoft.AspNetCore.Mvc;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Contracts;
using Persada.Pmo.ManagedService.WebApp.Interfaces;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSiteList;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSiteDetail;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.ManagedService;

public sealed class ManagedServiceEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.ManagedService.GetSiteList, GetSiteListAsync);
        app.MapPost(ApiEndpoints.ManagedService.GetSiteDetail, GetSiteDetailAsync);

        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.ManagedServiceV2.GetSiteList, GetSiteListAsync);
        v2.MapPost(ApiEndpoints.ManagedServiceV2.GetSiteDetail, GetSiteDetailAsync);
    }

    internal static async Task<IResult> GetSiteListAsync([FromBody] GetSiteListRequest request,
        [FromServices] SiteHandler siteHandler)
    {
        Either<IError, IReadOnlyList<SiteSnippetDto>> result = await siteHandler
            .GetSiteSnippetsAsync();

        return result.Match(
            onSuccess: sites =>
            {
                var response = new GetSiteListResponse(sites);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetSiteDetailAsync([FromBody] GetSiteDetailRequest request,
        [FromServices] SiteHandler siteHandler)
    {
        SiteFilter filter = SiteFilter.FilterOnlySiteId(request.SiteId);

        Either<IError, SiteDetailDto> result = await siteHandler
            .GetSiteDetailAsync(filter);

        return result.Match(
            onSuccess: sites =>
            {
                var response = new GetSiteDetailResponse(sites);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}