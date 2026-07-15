using System.Text.Json;
using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class PreventiveMaintenanceHandler
{
    private readonly ILogger<PreventiveMaintenanceHandler> _logger;
    private readonly Repository _repository;

    public PreventiveMaintenanceHandler(ILogger<PreventiveMaintenanceHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, Success>> AddPmChecklistAsync(PmChecklist checklist)
    {
        try
        {
            await _repository.AddPmChecklistAsync(checklist);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddBulkAddPmChecklistAsync(IEnumerable<PmChecklist> checklist)
    {
        try
        {
            await _repository.AddBulkPmChecklistAsync(checklist);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> EditPmChecklistAsync(PmChecklist checklist)
    {
        try
        {
            await _repository.EditPmChecklistAsync(checklist);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<PmChecklistDto>>> GetPmChecklistAsync(PmChecklistFilter filter)
    {
        try
        {
            IReadOnlyList<PmChecklistDto> pmChecklist = await _repository.GetPmChecklistAsync(filter);
            return Either<IError, IReadOnlyList<PmChecklistDto>>.Success(pmChecklist);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<PmChecklistDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<string>>> GetPmChecklistScopeSectionsAsync()
    {
        try
        {
            var sectionList = await _repository.GetPmChecklistScopeSectionsAsync();
            return Either<IError, IReadOnlyList<string>>.Success(sectionList);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<string>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddPreventiveMaintenanceAsync(PreventiveMaintenance maintenance,
        bool isDrafting = false)
    {
        try
        {
            await _repository.AddPreventiveMaintenanceAsync(maintenance, isDrafting);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdateMaintenanceDetailsAsync(Guid pmId, JsonElement maintenanceDetails)
    {
        try
        {
            await _repository.UpdateMaintenanceDetailsAsync(pmId, maintenanceDetails);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> ReviewPreventiveMaintenanceAsync(Guid pmId, bool isApproved, string remark)
    {
        try
        {
            await _repository.ReviewPreventiveMaintenanceAsync(pmId, isApproved, remark);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<PmSectionDto>>> GetPreventiveMaintenanceByTaskIdAsync(Guid taskId)
    {
        try
        {
            IReadOnlyList<PmSectionDto> maintenances = await _repository
                .GetPreventiveMaintenanceByTaskIdAsync(taskId);

            return Either<IError, IReadOnlyList<PmSectionDto>>.Success(maintenances);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<PmSectionDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> UpdatePmChecklistDisplayOrderAsync(
        IEnumerable<PmChecklistDisplayOrderDto> pmChecklists)
    {
        try
        {
            await _repository.UpdatePmChecklistDisplayOrderAsync(pmChecklists);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Failed to update preventive maintenance display order. {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }
}