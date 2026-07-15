using Persada.Pmo.ManagedService.Core.Models.Filters;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetPmChecklist;

public record GetPmChecklistRequest(PmChecklistFilter Filter);