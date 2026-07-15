using Microsoft.Extensions.Logging;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Repositories;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.Core.Handlers;

public sealed class TaskHandler
{
    private readonly ILogger<TaskHandler> _logger;
    private readonly Repository _repository;

    public TaskHandler(ILogger<TaskHandler> logger,
        Repository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Either<IError, Success>> AddPmTaskAsync(PolymorphicTask task)
    {
        try
        {
            await _repository.AddPmTaskAsync(task);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AddAuditTaskAsync(PolymorphicTask task)
    {
        try
        {
            await _repository.AddAuditTaskAsync(task);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<TaskDetailDto>>> GetAssignedTasksAsync(
        Guid assignedTo,
        string? taskStatus = null)
    {
        try
        {
            IReadOnlyList<TaskDetailDto> tasks = await _repository
                .GetAssignedTasksAsync(
                    assignedTo,
                    taskStatus);

            return Either<IError, IReadOnlyList<TaskDetailDto>>.Success(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<TaskDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, IReadOnlyList<TaskDetailDto>>> GetDelegatedSpvTasksAsync(
        Guid delegateSpvTo,
        string? taskStatus = null)
    {
        try
        {
            IReadOnlyList<TaskDetailDto> tasks = await _repository
                .GetDelegatedSpvTasksAsync(
                    delegateSpvTo,
                    taskStatus);

            return Either<IError, IReadOnlyList<TaskDetailDto>>.Success(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<TaskDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, TaskDetailDto>> GetTaskDetailByIdAsync(Guid taskId)
    {
        try
        {
            TaskDetailDto? task = await _repository.GetTaskDetailByIdAsync(taskId);

            if (task is not null)
                return Either<IError, TaskDetailDto>.Success(task);
            else
                return Either<IError, TaskDetailDto>.Error(new InternalServerError("404"));

        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, TaskDetailDto>.Error(new InternalServerError(ex.Message));
        }
    }

    // TODO: to be obsolete
    public async Task<Either<IError, IReadOnlyList<TaskDetailDto>>> GetTaskDetailsAsync()
    {
        try
        {
            PagedResult<TaskDetailDto> result = await _repository.GetTaskDetailsAsync(
                filter: new TaskFilter([]),
                offset: 0,
                limit: int.MaxValue);

            return Either<IError, IReadOnlyList<TaskDetailDto>>.Success(result.Items);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, IReadOnlyList<TaskDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, PagedResult<TaskDetailDto>>> GetTaskDetailsAsync(
        TaskFilter filter,
        int skip,
        int take)
    {
        try
        {
            PagedResult<TaskDetailDto> tasks = await _repository.GetTaskDetailsAsync(
                filter: filter,
                offset: skip,
                limit: take);

            // includes PM sections on preventive_maintenance task type
            foreach (TaskDetailDto task in tasks.Items)
            {
                SemaphoreSlim semaphore = new SemaphoreSlim(5);

                IEnumerable<Task> pmTasks = tasks.Items
                    .Where(task => task.IsPmTask)
                    .Select(async task =>
                    {
                        await semaphore.WaitAsync();

                        try
                        {
                            task.PmSections = await _repository
                                .GetPreventiveMaintenanceByTaskIdAsync(task.Id);
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    });

                await Task.WhenAll(pmTasks);
            }

            return Either<IError, PagedResult<TaskDetailDto>>.Success(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, PagedResult<TaskDetailDto>>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> TakeTaskAsync(Guid taskId)
    {
        try
        {
            await _repository.TakeTaskAsync(taskId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> CompleteTaskAsync(Guid taskId)
    {
        try
        {
            await _repository.CompleteTaskAsync(taskId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> ReopenTaskAsync(Guid taskId)
    {
        try
        {
            await _repository.ReopenTaskAsync(taskId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }

    public async Task<Either<IError, Success>> AppendDelegatedSpvToAsync(Guid taskId, Guid spvId)
    {
        try
        {
            await _repository.AppendDelegatedSpvToAsync(taskId, spvId);
            return Either<IError, Success>.Success(Success.Default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Something went wrong: {ex}", ex);
            return Either<IError, Success>.Error(new InternalServerError(ex.Message));
        }
    }
}