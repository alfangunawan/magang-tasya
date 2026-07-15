namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetAssignedTasks;

public record GetAssignedTasksRequest(
    Guid AssignedTo,
    string? TaskStatus = null);