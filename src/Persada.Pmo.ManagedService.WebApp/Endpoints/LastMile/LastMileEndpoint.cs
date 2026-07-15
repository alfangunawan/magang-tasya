using Microsoft.AspNetCore.Mvc;
using AliasTopan.EitherPattern;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Contracts.SubmitLastMileAudit;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetLastMilePreviews;
using Persada.Pmo.ManagedService.WebApp.Interfaces;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetLastMileDetailById;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.LastMile;

public sealed class LastMileEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.LastMile.SubmitLastMileAudit, SubmitLastMileAuditAsync);
        app.MapPost(ApiEndpoints.LastMile.GetLastMilePreviews, GetLastMilePreviewsAsync);
        app.MapPost(ApiEndpoints.LastMile.GetLastMileDetailById, GetLastMileDetailByIdAsync);

        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.LastMileV2.SubmitLastMileAudit, SubmitLastMileAuditAsync);
        v2.MapPost(ApiEndpoints.LastMileV2.GetLastMilePreviews, GetLastMilePreviewsAsync);
        v2.MapPost(ApiEndpoints.LastMileV2.GetLastMileDetailById, GetLastMileDetailByIdAsync);
    }

    internal static async Task<IResult> SubmitLastMileAuditAsync([FromBody] SubmitLastMileAuditRequest request,
        [FromServices] LastMileHandler lastMileHandler)
    {
        Core.Models.Entities.LastMile lastMileAudit = new Core.Models.Entities.LastMile
        {
            TaskId = request.TaskId,
            DeviceAuditId = request.DeviceAuditId,
            IspSubscription = request.InternetServiceProvider,
            HomePassName = request.HomeOwnerName,
            HomePassPhoneNumber = request.HomeOwnerPhoneNumber,
            HomePassCoordinate = new Point(
                (double)request.Longitude,
                (double)request.Latitude)
                { SRID = 4326 },
            HomePassAddress = request.HomeAddress,
            HomePassNumber = request.HomeNumber,
            HomePassDetail = request.HomeDetail,
            Remark = request.Remark,
            CreatedBy = request.CreatedBy
        };

        Either<IError, Success> result = await lastMileHandler
            .AddLastMileAuditAsync(lastMileAudit);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new SubmitLastMileAuditResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetLastMilePreviewsAsync([FromBody] GetLastMileIPreviewsRequest request,
        [FromServices] LastMileHandler lastMileHandler)
    {
        LastMileFilter filter = new LastMileFilter(
            request.TaskId,
            request.AuditId);

        Either<IError, IReadOnlyList<LastMilePreviewDto>> result = await lastMileHandler
            .GetLastMilePreviewsAsync(filter);

        return result.Match(
            onSuccess: lastMiles =>
            {
                var response = new GetLastMilePreviewsResponse(lastMiles);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetLastMileDetailByIdAsync([FromBody] GetLastMileDetailByIdRequest request,
        [FromServices] LastMileHandler lastMileHandler)
    {
        Either<IError, LastMileDetailDto> result = await lastMileHandler
            .GetLastMileDetailByIdAsync(request.LastMileId);

        return result.Match(
            onSuccess: lastMile =>
            {
                var response = new GetLastMileDetailByIdResponse(lastMile);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}