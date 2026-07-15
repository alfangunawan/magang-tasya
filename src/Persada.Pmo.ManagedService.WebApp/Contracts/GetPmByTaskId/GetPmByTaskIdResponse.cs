using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetPmByTaskId;

public record GetPmByTaskIdResponse(IReadOnlyList<PmSectionDto> PreventiveMaintenances);