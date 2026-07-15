using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Common;

namespace Persada.Pmo.ManagedService.Core.Services;

public sealed class IspAcquisitionHandler
{
    private readonly ILogger<IspAcquisitionHandler> _logger;
    private readonly Repository _repository;

    public IspAcquisitionHandler(ILogger<IspAcquisitionHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, Success>> AddIspAcquisitionAsync(IspAcquisition ispAcquisition)
    {
        try
        {
            await _repository.AddIspAcquisitionAsync(ispAcquisition);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    //TODO: To be obsolete
    public async Task<Either<IError, IReadOnlyList<IspAcquisition>>> GetIspAcquisitionsAsync()
    {
        try
        {
            IReadOnlyList<IspAcquisition> ispAcquisition = await _repository.GetIspAcquisitionsAsync();
            return Either<IError, IReadOnlyList<IspAcquisition>>.Success(ispAcquisition);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<IspAcquisition>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<IspAcquisition>>> GetIspAcquisitionsAsync(
        IspAcquisitionFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<IspAcquisition> ispAcquisition = await _repository.GetIspAcquisitionsAsync(
                filter: filter,
                offset: skip,
                limit: take);

            return Either<IError, PagedResult<IspAcquisition>>.Success(ispAcquisition);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<IspAcquisition>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddIspAcquisitionAreaAsync(IspAcquisitionArea ispAcquisitionArea)
    {
        try
        {
            await _repository.AddIspAcquisitionAreaAsync(ispAcquisitionArea);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<IspAcquisitionArea>>> GetIspAcquisitionAreasAsync(Guid ispId)
    {
        try
        {
            IReadOnlyList<IspAcquisitionArea> ispAreas = await _repository.GetIspAcquisitionAreasAsync(ispId);
            return Either<IError, IReadOnlyList<IspAcquisitionArea>>.Success(ispAreas);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<IspAcquisitionArea>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<IspAcquisitionAreaDto>>> GetIspAcquisitionAreasAsync(
        IspAcquisitionAreaFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<IspAcquisitionAreaDto> ispAreas = await _repository.GetIspAcquisitionAreasAsync(
                filter: filter,
                offset: skip,
                limit: take);

            return Either<IError, PagedResult<IspAcquisitionAreaDto>>.Success(ispAreas);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<IspAcquisitionAreaDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, DeviceAuditPreviewDto>> AddIspAcquisitionDeviceAuditAsync(IspAcquisitionDeviceAudit deviceAudit)
    {
        try
        {
            DeviceAuditPreviewDto preview = await _repository.AddIspAcquisitionDeviceAuditAsync(deviceAudit);
            return Either<IError, DeviceAuditPreviewDto>.Success(preview);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, DeviceAuditPreviewDto>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> EditIspAcquisitionDeviceAuditAsync(IspAcquisitionDeviceAudit deviceAudit)
    {
        try
        {
            await _repository.EditIspAcquisitionDeviceAuditAsync(deviceAudit);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, DeviceAuditDetailDto?>> GetDeviceAuditByIdAsync(Guid deviceAuditId)
    {
        try
        {
            DeviceAuditDetailDto? audit = await _repository.GetDeviceAuditByIdAsync(deviceAuditId);
            return Either<IError, DeviceAuditDetailDto?>.Success(audit);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, DeviceAuditDetailDto?>.Error(new InternalServerError(ex.Message));
        }
    }


    public async Task<Either<IError, IReadOnlyList<DeviceAuditDetailDto>>> GetDeviceAuditsByTaskIdAsync(Guid taskId)
    {
        try
        {
            IReadOnlyList<DeviceAuditDetailDto> audits = await _repository.GetDeviceAuditsByTaskIdAsync(taskId);
            return Either<IError, IReadOnlyList<DeviceAuditDetailDto>>.Success(audits);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<DeviceAuditDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<DeviceAuditDetailDto>>> GetDeviceAuditsAsync(
        DeviceAuditFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<DeviceAuditDetailDto> audits = await _repository.GetDeviceAuditsAsync(
                filter: filter,
                offset: skip,
                limit: take);

            return Either<IError, PagedResult<DeviceAuditDetailDto>>.Success(audits);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<DeviceAuditDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateIspAcquisitionInfoAsync(IspAcquisition ispAcquisition)
    {
        try
        {
            await _repository.UpdateIspAcquisitionInfoAsync(ispAcquisition);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateIspAcquisitionAreaInfoAsync(IspAcquisitionArea ispAcquisitionArea)
    {
        try
        {
            await _repository.UpdateIspAcquisitionAreaInfoAsync(ispAcquisitionArea);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }
}