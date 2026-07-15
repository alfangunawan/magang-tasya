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

public sealed class SiteKeyCheckoutHandler
{
    private readonly ILogger<SiteKeyCheckoutHandler> _logger;
    private readonly Repository _repository;

    public SiteKeyCheckoutHandler(ILogger<SiteKeyCheckoutHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, SiteKeyCheckout>> AddSiteKeyCheckoutAsync(SiteKeyCheckout keyCheckout)
    {
        try
        {
            keyCheckout = await _repository.AddSiteKeyCheckoutAsync(keyCheckout);
            return Either<IError, SiteKeyCheckout>.Success(keyCheckout);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SiteKeyCheckout>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<SiteKeyCheckoutDetailDto>>> GetAllSiteKeyCheckoutDetailAsync(
        KeyCheckoutFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<SiteKeyCheckoutDetailDto> keyCheckout = await _repository
                .GetAllSiteKeyCheckoutDetailAsync(
                    filter: filter,
                    offset: skip,
                    limit: take);

            return Either<IError, PagedResult<SiteKeyCheckoutDetailDto>>.Success(keyCheckout);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<SiteKeyCheckoutDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, SiteKeyCheckoutDetailDto?>> GetSiteKeyCheckoutDetailAsync(
        string email,
        string checkoutNumber)
    {
        try
        {
            SiteKeyCheckoutDetailDto? keyCheckout = await _repository
                .GetSiteKeyCheckoutDetailByIdAsync(email, checkoutNumber);

            return Either<IError, SiteKeyCheckoutDetailDto?>.Success(keyCheckout);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, SiteKeyCheckoutDetailDto?>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<SiteKeyCheckoutDetailDto>>> GetSiteKeyCheckoutDetailsByFmIdAsync(
        Guid fmId)
    {
        try
        {
            IReadOnlyList<SiteKeyCheckoutDetailDto> keyCheckouts = await _repository
                .GetSiteKeyCheckoutDetailsByFmIdAsync(fmId);

            return Either<IError, IReadOnlyList<SiteKeyCheckoutDetailDto>>.Success(keyCheckouts);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<SiteKeyCheckoutDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateOnKeyCheckedOutAsync(
        Guid keyCheckoutId,
        JsonElement checkoutDetail)
    {
        try
        {
            await _repository.UpdateOnKeyCheckedOutAsync(keyCheckoutId, checkoutDetail);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateOnKeyReturnedAsync(
        Guid keyCheckoutId,
        JsonElement returnDetail)
    {
        try
        {
            await _repository.UpdateOnKeyReturnedAsync(keyCheckoutId, returnDetail);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateOnCheckoutRejectedAsync(Guid keyCheckoutId)
    {
        try
        {
            await _repository.UpdateOnCheckoutRejectedAsync(keyCheckoutId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateOnCheckoutCancelledAsync(Guid keyCheckoutId)
    {
        try
        {
            await _repository.UpdateOnCheckoutCancelledAsync(keyCheckoutId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }
}