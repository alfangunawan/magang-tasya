using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.EditPm;

public record EditPmRequest(
    Guid PmId,
    JsonElement MaintenanceDetails);