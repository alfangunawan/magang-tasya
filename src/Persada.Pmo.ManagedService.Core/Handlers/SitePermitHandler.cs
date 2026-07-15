using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class SitePermitHandler
{
    private readonly ILogger<SitePermitHandler> _logger;
    private readonly Repository _repository;
    private readonly QRCodeService _qRCodeService;

    public SitePermitHandler(ILogger<SitePermitHandler> logger,
        Repository repository,
        QRCodeService qRCodeService)
    {
        _logger = logger;
        _repository = repository;
        _qRCodeService = qRCodeService;
    }

    public async Task<Either<IError, IReadOnlyList<SitePermitApprovalSchema>>> GetPermitApprovalSchemaAsync()
    {
        try
        {
            IReadOnlyList<SitePermitApprovalSchema> schemas = await _repository
                .GetSitePermitApprovalSchemasAsync();

            return Either<IError, IReadOnlyList<SitePermitApprovalSchema>>.Success(schemas);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SitePermitApprovalSchema>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<SitePermitApprovalSchemaDetailDto>>> GetSitePermitApprovalSchemaDetailsAsync()
    {
        try
        {
            IReadOnlyList<SitePermitApprovalSchemaDetailDto> schemas = await _repository
                .GetSitePermitApprovalSchemaDetailsAsync();

            return Either<IError, IReadOnlyList<SitePermitApprovalSchemaDetailDto>>.Success(schemas);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SitePermitApprovalSchemaDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddSitePermitApprovalSchemasAsync(
        SitePermitApprovalSchema approvalSchema)
    {
        try
        {
            await _repository.AddSitePermitApprovalSchemaAsync(approvalSchema);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> EditSitePermitApprovalSchemasAsync(
        SitePermitApprovalSchema approvalSchema)
    {
        try
        {
            await _repository.EditSitePermitApprovalSchemasAsync(approvalSchema);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }


    public async Task<Either<IError, SitePermitDetailDto>> AddSitePermitAsync(
        SitePermitApplicant applicant,
        SitePermit permit)
    {
        try
        {
            SitePermitDetailDto permitDetail = await _repository
                .AddSitePermitAsync(applicant, permit);

            string qrCode = _qRCodeService.GeneratePermitQRCode(permitDetail.Id);

            permitDetail.SetQRCode(base64: qrCode);

            return Either<IError, SitePermitDetailDto>.Success(permitDetail);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SitePermitDetailDto>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, SitePermitDetailDto>> GetSitePermitDetailByIdAsync(Guid permitId)
    {
        try
        {
            SitePermitDetailDto? permitDetail = await _repository.GetSitePermitDetailByIdAsync(permitId);

            if (permitDetail is not null)
            {
                IReadOnlyList<SitePermitAssessmentDto> assessment = await _repository
                    .GetSitePermitAssessmentsAsync(permitDetail.Id);

                string qrCode = _qRCodeService.GeneratePermitQRCode(permitDetail.Id);

                permitDetail.SetPermitAssessments(assessment);
                permitDetail.SetQRCode(base64: qrCode);

                return Either<IError, SitePermitDetailDto>.Success(permitDetail);
            }
            else
                return Either<IError, SitePermitDetailDto>.Error(new InternalServerError("404"));

        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SitePermitDetailDto>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<SitePermitDetailDto>>> GetSitePermitDetailsAsync(
        PermitFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<SitePermitDetailDto> permits = await _repository.GetSitePermitDetailsAsync(
                filter: filter,
                offset: skip,
                limit: take);

            List<Task> tasks = permits.Items
                .Select(async permit =>
                {
                    IReadOnlyList<SitePermitAssessmentDto> assessment =
                        await _repository.GetSitePermitAssessmentsAsync(permit.Id);

                    permit.SetPermitAssessments(assessment);
                })
                .ToList();

            await Task.WhenAll(tasks);

            return Either<IError, PagedResult<SitePermitDetailDto>>.Success(permits);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<SitePermitDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<SitePermitPreviewDto>>> GetSitePermitPreviewsByApplicantAsync(
        string applicantEmail)
    {
        try
        {
            IReadOnlyList<SitePermitPreviewDto> permits = await _repository
                .GetSitePermitPreviewsByApplicantAsync(applicantEmail);

            return Either<IError, IReadOnlyList<SitePermitPreviewDto>>.Success(permits);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SitePermitPreviewDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<SitePermitDetailDto>>> GetSitePermitOnWaitingApprovalsAsync(
        Guid approverUserId,
        int skip,
        int take)
    {
        try
        {
            PagedResult<SitePermitDetailDto> permits = await _repository.GetSitePermitOnWaitingApprovalsAsync(
                approverUserId: approverUserId,
                offset: skip,
                limit: take);

            List<Task> tasks = permits.Items
                .Select(async permit =>
                {
                    IReadOnlyList<SitePermitAssessmentDto> assessment =
                        await _repository.GetSitePermitAssessmentsAsync(permit.Id);

                    permit.SetPermitAssessments(assessment);
                })
                .ToList();

            await Task.WhenAll(tasks);

            return Either<IError, PagedResult<SitePermitDetailDto>>.Success(permits);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<SitePermitDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> ApprovePermitAsync(
        Guid permitId,
        Guid assessorId)
    {
        try
        {
            await _repository.AddSitePermitAssessmentAsync(
                permitId: permitId,
                assessmentResult: "approved",
                assessorId: assessorId);

            await _repository.ApprovePermitAsync(permitId);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> RejectPermitAsync(
        Guid permitId,
        Guid assessorId)
    {
        try
        {
            await _repository.AddSitePermitAssessmentAsync(
                permitId: permitId,
                assessmentResult: "rejected",
                assessorId: assessorId);

            await _repository.RejectPermitAsync(permitId);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> CancelPermitAsync(Guid permitId)
    {
        try
        {
            await _repository.CancelPermitAsync(permitId: permitId);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, SitePermitDetailDto?>> GetSitePermitDetailByPermitNumberAsync(string permitNumber)
    {
        try
        {
            SitePermitDetailDto? permit = await _repository.GetSitePermitDetailByPermitNumberAsync(
                permitNumber: permitNumber);

            return Either<IError, SitePermitDetailDto?>.Success(permit);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SitePermitDetailDto?>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<string>>> GetSitePermitCategoryAsync()
    {
        try
        {
            IReadOnlyList<string> permit = await _repository.GetSitePermitCategoryAsync();

            return Either<IError, IReadOnlyList<string>>.Success(permit);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<string>>.Error(new InternalServerError(ex.Message));
        }
    }
}