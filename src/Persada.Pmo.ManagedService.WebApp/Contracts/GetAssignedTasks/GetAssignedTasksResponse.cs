using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetAssignedTasks;

public record GetAssignedTasksResponse(IReadOnlyList<TaskDetailDto> Tasks);