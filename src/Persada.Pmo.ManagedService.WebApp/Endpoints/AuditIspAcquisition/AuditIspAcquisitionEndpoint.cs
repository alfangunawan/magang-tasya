using Microsoft.AspNetCore.Mvc;
using AliasTopan.EitherPattern;
using AliasTopan.SimplyValidate;
using NetTopologySuite.Geometries;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetDeviceAuditsByTaskId;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetAuditReport;
using Persada.Pmo.ManagedService.WebApp.Contracts.EditDeviceAudit;
using Persada.Pmo.ManagedService.WebApp.Contracts.SubmitDeviceAudit;
using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.AuditIspAcquisition;

public sealed class AuditIspAcquisitionEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.AuditIspAcquisition.SubmitDeviceAudit, SubmitDeviceAuditAsync);
        app.MapPost(ApiEndpoints.AuditIspAcquisition.EditDeviceAudit, EditDeviceAuditAsync);
        app.MapPost(ApiEndpoints.AuditIspAcquisition.GetDeviceAuditsByTaskId, GetDeviceAuditsByTaskIdAsync);
    
        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.AuditIspAcquisitionV2.SubmitDeviceAudit, SubmitDeviceAuditAsync);
        v2.MapPost(ApiEndpoints.AuditIspAcquisitionV2.EditDeviceAudit, EditDeviceAuditAsync);
        v2.MapPost(ApiEndpoints.AuditIspAcquisitionV2.GetDeviceAuditsByTaskId, GetDeviceAuditsByTaskIdAsync);
    }

    internal static async Task<IResult> SubmitDeviceAuditAsync([FromBody] SubmitDeviceAuditRequest request,
        [FromServices] IspAcquisitionHandler ispAcquisitionHandler)
    {
        bool isValid  = request.ValidateWithLog(out string jsonErrorLog);

        if (!isValid)
            return Results.UnprocessableEntity(jsonErrorLog.ToJsonElement());

        IspAcquisitionDeviceAudit deviceAudit = new IspAcquisitionDeviceAudit
        {
            TaskId = request.TaskId,
            IspAcquisitionAreaId = request.IspAcquisitionAreaId,
            DeviceCategory = request.DeviceCategory,
            DeviceName = request.DeviceName,
            AuditDetails = request.AuditDetails,
            ExactCoordinate = new Point(
                (double)request.Longitude,
                (double)request.Latitude)
                { SRID = 4326 },
            CreatedBy = request.CreatedBy,
            DependencyIds = request.DependencyIds
        };

        Either<IError, DeviceAuditPreviewDto> result = await ispAcquisitionHandler
            .AddIspAcquisitionDeviceAuditAsync(deviceAudit);

        return result.Match(
            onSuccess: preview =>
            {
                var response = new SubmitDeviceAuditResponse(preview);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> EditDeviceAuditAsync([FromBody] EditDeviceAuditRequest request,
        [FromServices] IspAcquisitionHandler ispAcquisitionHandler)
    {
        IspAcquisitionDeviceAudit deviceAudit = new IspAcquisitionDeviceAudit
        {
            Id = request.AuditId,
            TaskId = request.TaskId,
            IspAcquisitionAreaId = request.IspAcquisitionAreaId,
            DeviceCategory = request.DeviceCategory,
            DeviceName = request.DeviceName,
            AuditDetails = request.AuditDetails,
            ExactCoordinate = new Point(
                (double)request.Longitude,
                (double)request.Latitude)
                { SRID = 4326 },
            CreatedBy = request.CreatedBy,
            DependencyIds = request.DependencyIds
        };

        Either<IError, Success> result = await ispAcquisitionHandler
            .EditIspAcquisitionDeviceAuditAsync(deviceAudit);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new EditDeviceAuditResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetDeviceAuditsByTaskIdAsync([FromBody] GetDeviceAuditsByTaskIdRequest request,
        [FromServices] IspAcquisitionHandler ispAcquisitionHandler)
    {
        Either<IError, IReadOnlyList<DeviceAuditDetailDto>> result = await ispAcquisitionHandler
            .GetDeviceAuditsByTaskIdAsync(request.TaskId);

        return result.Match(
            onSuccess: audits =>
            {
                var response = new GetDeviceAuditsByTaskIdResponse(audits);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}