using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Models.Common;
using System.Text.Json;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class SiteSmartLockTokenCheckoutHandler
{
    private readonly ILogger<SiteSmartLockTokenCheckoutHandler> _logger;
    private readonly Repository _repository;

    public SiteSmartLockTokenCheckoutHandler(ILogger<SiteSmartLockTokenCheckoutHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, SiteSmartLockTokenCheckout>> AddSiteTokenCheckoutAsync(
        SiteSmartLockTokenCheckout tokenCheckout)
    {
        try
        {
            tokenCheckout = await _repository.AddSiteSmartLockTokenCheckoutAsync(tokenCheckout);
            return Either<IError, SiteSmartLockTokenCheckout>.Success(tokenCheckout);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SiteSmartLockTokenCheckout>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, SiteSmartLockTokenCheckoutDetailDto?>> GetSiteSmartLockTokenCheckoutDetailAsync(
        string email,
        string checkoutNumber)
    {
        try
        {
            SiteSmartLockTokenCheckoutDetailDto? permit = await _repository
                .GetSiteSmartLockTokenCheckoutDetailAsync(
                    email,
                    checkoutNumber);

            return Either<IError, SiteSmartLockTokenCheckoutDetailDto?>.Success(permit);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SiteSmartLockTokenCheckoutDetailDto?>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<SiteSmartLockTokenCheckoutDetailDto>>> GetAllSiteKeyCheckoutDetailsAsync(
        SmartLockTokenCheckoutFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<SiteSmartLockTokenCheckoutDetailDto> tokenCheckout = await _repository
                .GetAllSiteSmartLockTokenCheckoutDetailsAsync(
                    filter: filter,
                    offset: skip,
                    limit: take);

            return Either<IError, PagedResult<SiteSmartLockTokenCheckoutDetailDto>>.Success(tokenCheckout);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<SiteSmartLockTokenCheckoutDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }
    public async Task<Either<IError, Success>> ApproveSmartLockTokenCheckoutAsync(
        Guid checkoutId,
        Guid assessorUserId)
    {
        try
        {
            await _repository.ApproveSmartLockTokenCheckoutAsync(
                checkoutId,
                assessorUserId);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> RejectSmartLockTokenCheckoutAsync(
        Guid checkoutId,
        Guid assessorUserId)
    {
        try
        {
            await _repository.RejectSmartLockTokenCheckoutAsync(
                checkoutId,
                assessorUserId);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> CancelSmartLockTokenCheckoutAsync(
        Guid checkoutId,
        Guid assessorUserId)
    {
        try
        {
            await _repository.CancelSmartLockTokenCheckoutAsync(
                checkoutId,
                assessorUserId);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto>>> GetSmartLockTokenCheckoutsByEmailAsync(
        string requesterEmail)
    {
        try
        {
            IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto> checkouts = await _repository
                .GetSmartLockTokenCheckoutsByEmailAsync(requesterEmail);

            return Either<IError, IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto>>.Success(checkouts);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> SubmitCheckoutEvidenceAsync(
        Guid checkoutId,
        string[] checkoutEvidence)
    {
        try
        {
            await _repository.SubmitCheckoutEvidenceAsync(
                checkoutId,
                checkoutEvidence);

            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }
}