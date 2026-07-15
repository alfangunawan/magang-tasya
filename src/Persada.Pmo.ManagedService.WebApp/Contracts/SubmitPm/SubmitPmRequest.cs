using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.SubmitPm;

//TODO: add request validation
public record SubmitPmRequest(
    Guid TaskId,
    string SiteId,
    string ScopeSection,
    JsonElement MaintenanceDetails,
    bool IsDrafting,
    Guid CreatedBy,
    JsonElement? ChecklistSnapshot = null);