using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetPmChecklist;

public record GetPmChecklistResponse(IReadOnlyList<PmChecklistDto> PmChecklists);