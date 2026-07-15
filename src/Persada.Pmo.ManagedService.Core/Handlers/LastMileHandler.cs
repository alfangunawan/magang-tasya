using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Common;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class LastMileHandler
{
    private readonly ILogger<LastMileHandler> _logger;
    private readonly Repository _repository;

    public LastMileHandler(ILogger<LastMileHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, Success>> AddLastMileAuditAsync(LastMile lastMileAudit)
    {
        try
        {
            await _repository.AddLastMileAuditAsync(lastMileAudit);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<LastMilePreviewDto>>> GetLastMilePreviewsAsync(LastMileFilter filter)
    {
        try
        {
            IReadOnlyList<LastMilePreviewDto> lastMiles = await _repository.GetLastMilePreviewsAsync(filter);
            return Either<IError, IReadOnlyList<LastMilePreviewDto>>.Success(lastMiles);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<LastMilePreviewDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, LastMileDetailDto>> GetLastMileDetailByIdAsync(Guid lastMileId)
    {
        try
        {
            LastMileDetailDto lastMile = await _repository.GetLastMileDetailByIdAsync(lastMileId);
            return Either<IError, LastMileDetailDto>.Success(lastMile);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, LastMileDetailDto>.Error(new InternalServerError(ex.Message));
        }
    }
}