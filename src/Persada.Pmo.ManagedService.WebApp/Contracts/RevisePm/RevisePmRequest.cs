using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.RevisePm;

public record RevisePmRequest(
    Guid PmId,
    JsonElement MaintenanceDetails);