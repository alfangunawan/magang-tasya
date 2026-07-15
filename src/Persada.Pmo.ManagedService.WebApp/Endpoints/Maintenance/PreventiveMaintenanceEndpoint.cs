using Microsoft.AspNetCore.Mvc;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetPmChecklist;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetPmByTaskId;
using Persada.Pmo.ManagedService.WebApp.Contracts.EditPm;
using Persada.Pmo.ManagedService.WebApp.Contracts.SubmitPm;
using Persada.Pmo.ManagedService.WebApp.Contracts.RevisePm;
using Persada.Pmo.ManagedService.WebApp.Contracts.ReviewPm;
using Persada.Pmo.ManagedService.WebApp.Interfaces;
using Persada.Pmo.ManagedService.Core.Extensions;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.Maintenance;

public sealed class PreventiveMaintenanceEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.PreventiveMaintenance.GetPmChecklist, GetPmChecklistAsync);
        app.MapPost(ApiEndpoints.PreventiveMaintenance.GetPmByTaskId, GetPmByTaskIdAsync);
        app.MapPost(ApiEndpoints.PreventiveMaintenance.SubmitPm, SubmitPreventiveMaintenanceAsync);
        app.MapPost(ApiEndpoints.PreventiveMaintenance.EditPm, EditPreventiveMaintenanceAsync);
        app.MapPost(ApiEndpoints.PreventiveMaintenance.RevisePm, RevisePreventiveMaintenanceAsync);
        app.MapPost(ApiEndpoints.PreventiveMaintenance.ReviewPm, ReviewPreventiveMaintenanceAsync);

        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.PreventiveMaintenanceV2.GetPmChecklist, GetPmChecklistAsync);
        v2.MapPost(ApiEndpoints.PreventiveMaintenanceV2.GetPmByTaskId, GetPmByTaskIdAsync);
        v2.MapPost(ApiEndpoints.PreventiveMaintenanceV2.SubmitPm, SubmitPreventiveMaintenanceAsync);
        v2.MapPost(ApiEndpoints.PreventiveMaintenanceV2.EditPm, EditPreventiveMaintenanceAsync);
        v2.MapPost(ApiEndpoints.PreventiveMaintenanceV2.RevisePm, RevisePreventiveMaintenanceAsync);
        v2.MapPost(ApiEndpoints.PreventiveMaintenanceV2.ReviewPm, ReviewPreventiveMaintenanceAsync);
    }

    internal static async Task<IResult> GetPmChecklistAsync([FromBody] GetPmChecklistRequest request,
        [FromServices] PreventiveMaintenanceHandler pmHandler)
    {
        Either<IError, IReadOnlyList<PmChecklistDto>> result = await pmHandler
            .GetPmChecklistAsync(request.Filter);

        return result.Match(
            onSuccess: checklist =>
            {
                var response = new GetPmChecklistResponse(checklist);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> ReviewPreventiveMaintenanceAsync([FromBody] ReviewPmRequest request,
        [FromServices] PreventiveMaintenanceHandler pmHandler)
    {
        Either<IError, Success> result = await pmHandler
            .ReviewPreventiveMaintenanceAsync(
                request.PmId,
                request.IsApproved,
                request.Remark);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new ReviewPmResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> RevisePreventiveMaintenanceAsync([FromBody] RevisePmRequest request,
        [FromServices] PreventiveMaintenanceHandler pmHandler)
    {
        if (request.MaintenanceDetails.IsEmptyJson())
            return Results.UnprocessableEntity("Empty 'MaintenanceDetails'");

        Either<IError, Success> result = await pmHandler
            .UpdateMaintenanceDetailsAsync(
                request.PmId,
                request.MaintenanceDetails);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new RevisePmResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> EditPreventiveMaintenanceAsync([FromBody] EditPmRequest request,
        [FromServices] PreventiveMaintenanceHandler pmHandler)
    {
        if (request.MaintenanceDetails.IsEmptyJson())
            return Results.UnprocessableEntity("Empty 'MaintenanceDetails'");

        Either<IError, Success> result = await pmHandler
            .UpdateMaintenanceDetailsAsync(
                request.PmId,
                request.MaintenanceDetails);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new EditPmResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> SubmitPreventiveMaintenanceAsync([FromBody] SubmitPmRequest request,
        [FromServices] PreventiveMaintenanceHandler pmHandler)
    {
        if (request.MaintenanceDetails.IsEmptyJson())
            return Results.UnprocessableEntity("Empty 'MaintenanceDetails'");

        PreventiveMaintenance maintenance = new PreventiveMaintenance
        {
            TaskId = request.TaskId,
            SiteId = request.SiteId,
            ScopeSection = request.ScopeSection,
            MaintenanceDetails = request.MaintenanceDetails,
            CreatedBy = request.CreatedBy,
            ChecklistSnapshot = request.ChecklistSnapshot
        };

        Either<IError, Success> result = await pmHandler
            .AddPreventiveMaintenanceAsync(maintenance, request.IsDrafting);

        return result.Match(
            onSuccess: _ =>
            {
                return Results.Ok();
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetPmByTaskIdAsync([FromBody] GetPmByTaskIdRequest request,
        [FromServices] PreventiveMaintenanceHandler pmHandler)
    {
        Either<IError, IReadOnlyList<PmSectionDto>> result = await pmHandler
            .GetPreventiveMaintenanceByTaskIdAsync(request.TaskId);

        return result.Match(
            onSuccess: pm =>
            {
                var response = new GetPmByTaskIdResponse(pm);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}