namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetDelegatedSpvTasks;

public record GetDelegatedSpvTasksRequest(
    Guid DelegatedSpvTo,
    string? TaskStatus = null);