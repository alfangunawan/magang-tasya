using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetDelegatedSpvTasks;

public record GetDelegatedSpvTasksResponse(IReadOnlyList<TaskDetailDto> Tasks);
