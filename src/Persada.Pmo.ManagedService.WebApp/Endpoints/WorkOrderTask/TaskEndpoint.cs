using Microsoft.AspNetCore.Mvc;
using AliasTopan.EitherPattern;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Contracts;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetAssignedTasks;
using Persada.Pmo.ManagedService.WebApp.Contracts.TakeTask;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetTaskById;
using Persada.Pmo.ManagedService.WebApp.Contracts.GetDelegatedSpvTasks;
using Persada.Pmo.ManagedService.WebApp.Contracts.CloseTask;
using Persada.Pmo.ManagedService.WebApp.Interfaces;

namespace Persada.Pmo.ManagedService.WebApp.Endpoints.WorkOrderTask;

public sealed class TaskEndpoint : IEndpointDefinition
{
    public void DefineEndpoints(WebApplication app)
    {
        app.MapPost(ApiEndpoints.Task.GetAssignedTasks, GetAssignedTasksAsync);
        app.MapPost(ApiEndpoints.Task.GetDelegatedSpvTasks, GetDelegatedSpvTasksAsync);
        app.MapPost(ApiEndpoints.Task.GetTask, GetTaskAsync);
        app.MapPost(ApiEndpoints.Task.TakeTask, TakeTaskAsync);
        app.MapPost(ApiEndpoints.Task.CloseTask, CloseTaskAsync);

        RouteGroupBuilder v2 = app.MapGroup("")
            .RequireAuthorization("ApiKey");

        v2.MapPost(ApiEndpoints.TaskV2.GetAssignedTasks, GetAssignedTasksAsync);
        v2.MapPost(ApiEndpoints.TaskV2.GetDelegatedSpvTasks, GetDelegatedSpvTasksAsync);
        v2.MapPost(ApiEndpoints.TaskV2.GetTask, GetTaskAsync);
        v2.MapPost(ApiEndpoints.TaskV2.TakeTask, TakeTaskAsync);
        v2.MapPost(ApiEndpoints.TaskV2.CloseTask,CloseTaskAsync);
    }

    internal static async Task<IResult> GetAssignedTasksAsync([FromBody] GetAssignedTasksRequest request,
        [FromServices] TaskHandler taskHandler)
    {
        Either<IError, IReadOnlyList<TaskDetailDto>> result = await taskHandler
            .GetAssignedTasksAsync(
                assignedTo: request.AssignedTo,
                taskStatus: request.TaskStatus);

        return result.Match(
            onSuccess: tasks =>
            {
                var response = new GetAssignedTasksResponse(tasks);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetDelegatedSpvTasksAsync([FromBody] GetDelegatedSpvTasksRequest request,
        [FromServices] TaskHandler taskHandler)
    {
        Either<IError, IReadOnlyList<TaskDetailDto>> result = await taskHandler
            .GetDelegatedSpvTasksAsync(
                delegateSpvTo: request.DelegatedSpvTo,
                taskStatus: request.TaskStatus);

        return result.Match(
            onSuccess: tasks =>
            {
                var response = new GetDelegatedSpvTasksResponse(tasks);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> GetTaskAsync([FromBody] GetTaskByIdRequest request,
        [FromServices] TaskHandler taskHandler)
    {
        Either<IError, TaskDetailDto> result = await taskHandler
            .GetTaskDetailByIdAsync(request.TaskId);

        return result.Match(
            onSuccess: task =>
            {
                var response = new GetTaskByIdResponse(task);
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> TakeTaskAsync([FromBody] TakeTaskRequest request,
        [FromServices] TaskHandler taskHandler)
    {
        var result = await taskHandler
            .TakeTaskAsync(request.TaskId);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new TakeTaskResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }

    internal static async Task<IResult> CloseTaskAsync([FromBody] CloseTaskRequest request,
        [FromServices] TaskHandler taskHandler)
    {
        var result = await taskHandler
            .CompleteTaskAsync(request.TaskId);

        return result.Match(
            onSuccess: _ =>
            {
                var response = new CloseTaskResponse();
                return Results.Ok(response);
            },
            onError: error =>
            {
                return Results.BadRequest(error);
            });
    }
}