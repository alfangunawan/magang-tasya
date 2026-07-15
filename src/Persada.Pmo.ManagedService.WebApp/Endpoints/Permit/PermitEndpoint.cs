using AliasTopan.EitherPattern;
using Microsoft.AspNetCore.Mvc;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Contracts.DownloadPermitDocument;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitApprovalSchemas;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitDetailById;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitOnWaitingApprovals;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitPreviewsByApplicant;
using Persada.Pmo.ManagedService.WebApp.Contracts.SitePermitApprove;
using Persada.Pmo.ManagedService.WebApp.Contracts.SitePermitReject;
using Persada.Pmo.ManagedService.WebApp.Contracts.SubmitPermitRequest;
using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.Permit;

public sealed class PermitEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.Permit.GetPermitApprovalSchemas, GetSitePermitApprovalSchemasAsync);
        app.MapPost(ApiEndpoints.Permit.GetPermitOnWaitingApprovals, GetPermitOnWaitingApprovalsAsync);
        app.MapPost(ApiEndpoints.Permit.GetPermitDetail, GetPermitDetailAsync);
        app.MapPost(ApiEndpoints.Permit.GetPermitListByApplicant, GetPermitListByApplicantAsync);
        app.MapPost(ApiEndpoints.Permit.SubmitPermitRequest, SubmitPermitRequestAsync);
        app.MapPost(ApiEndpoints.Permit.ApprovePermit, ApprovePermitAsync);
        app.MapPost(ApiEndpoints.Permit.RejectPermit, RejectPermitAsync);
        app.MapPost(ApiEndpoints.Permit.DownloadPermitDocument, DownloadPermitDocumentAsync);

        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.PermitV2.GetPermitApprovalSchemas, GetSitePermitApprovalSchemasAsync);
        v2.MapPost(ApiEndpoints.PermitV2.GetPermitOnWaitingApprovals, GetPermitOnWaitingApprovalsAsync);
        v2.MapPost(ApiEndpoints.PermitV2.GetPermitDetail, GetPermitDetailAsync);
        v2.MapPost(ApiEndpoints.PermitV2.GetPermitListByApplicant, GetPermitListByApplicantAsync);
        v2.MapPost(ApiEndpoints.PermitV2.SubmitPermitRequest, SubmitPermitRequestAsync);
        v2.MapPost(ApiEndpoints.PermitV2.ApprovePermit, ApprovePermitAsync);
        v2.MapPost(ApiEndpoints.PermitV2.RejectPermit, RejectPermitAsync);
        v2.MapPost(ApiEndpoints.PermitV2.DownloadPermitDocument, DownloadPermitDocumentAsync);
    }

    internal static async Task<IResult> GetSitePermitApprovalSchemasAsync([FromBody] GetPermitApprovalSchemasRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {
        Either<IError, IReadOnlyList<SitePermitApprovalSchema>> result = await sitePermitHandler
            .GetPermitApprovalSchemaAsync();

        return result.Match(
            onSuccess: schemas =>
            {
                var response = new GetPermitApprovalSchemasResponse(schemas);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetPermitOnWaitingApprovalsAsync([FromBody] GetSitePermitOnWaitingApprovalsRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {
        var result = await sitePermitHandler
            .GetSitePermitOnWaitingApprovalsAsync(
                approverUserId: request.ApproverUserId,
                skip: 0,
                take: int.MaxValue);

        return result.Match(
            onSuccess: pagedResult =>
            {
                var response = new GetSitePermitOnWaitingApprovalsResponse(pagedResult.Items);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetPermitDetailAsync([FromBody] GetSitePermitDetailByIdRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {
        Either<IError, SitePermitDetailDto> result = await sitePermitHandler
            .GetSitePermitDetailByIdAsync(request.PermitId);

        return result.Match(
            onSuccess: permit =>
            {
                var response = new GetSitePermitDetailByIdResponse(permit);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetPermitListByApplicantAsync([FromBody] GetSitePermitPreviewsByApplicantRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {
        Either<IError, IReadOnlyList<SitePermitPreviewDto>> result = await sitePermitHandler
            .GetSitePermitPreviewsByApplicantAsync(request.ApplicantEmail);

        return result.Match(
            onSuccess: list =>
            {
                var response = new GetSitePermitPreviewsByApplicantResponse(list);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> SubmitPermitRequestAsync([FromBody] SubmitPermitRequestRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {

        SitePermitApplicant applicant = new SitePermitApplicant
        {
            Scope = request.UserScope,
            FullName = request.FullName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Nik = request.Nik,
            KtpPhoto = request.KtpPhoto,
            CompanyName = request.CompanyName,
            CompanyIdCardPhoto = request.CompanyIdCardPhoto,
            PurposeVisit = request.PurposeVisit
        };

        SitePermit permitRequest = new SitePermit
        {
            PermitCategory = request.PermitCategory,
            ApprovalLine = request.ApprovalLine.ToArray(),
            SiteId = request.SiteId,
            ValidFrom = request.ValidFrom.ToUniversalTime(),
            ValidTo = request.ValidTo.ToUniversalTime()
        };

        Either<IError, SitePermitDetailDto> result = await sitePermitHandler
            .AddSitePermitAsync(applicant, permitRequest);

        return result.Match(
            onSuccess: permit =>
            {
                var response = new SubmitPermitRequestResponse(permit);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> ApprovePermitAsync([FromBody] SitePermitApproveRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {
        var result = await sitePermitHandler
            .ApprovePermitAsync(
                request.PermitId,
                request.AssessorId);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new SitePermitApproveResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> RejectPermitAsync([FromBody] SitePermitRejectRequest request,
        [FromServices] SitePermitHandler sitePermitHandler)
    {
        var result = await sitePermitHandler
            .RejectPermitAsync(
                request.PermitId,
                request.AssessorId);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new SitePermitRejectResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> DownloadPermitDocumentAsync([FromBody] DownloadPermitDocumentRequest request,
            [FromServices] SitePermitHandler sitePermitHandler,
            [FromServices] PermitDocumentPdfService permitDocumentPdfService)
        {
            Either<IError, SitePermitDetailDto> result = await sitePermitHandler
                .GetSitePermitDetailByIdAsync(request.PermitId);

            return await result.MatchAsync(
                onSuccess: async permit =>
                {
                    byte[] pdf = await permitDocumentPdfService.GeneratePermitPdfAsync(permit);

                    return Results.File(
                        fileContents: pdf,
                        contentType: "application/pdf",
                        fileDownloadName: $"permit-{request.PermitId}.pdf");
                },
                onError: error =>
                {
                    return Task.FromResult(Results.BadRequest(error));
                });
        }
}