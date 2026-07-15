using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.OnKeyReturn;

public record OnKeyReturnRequest(
    Guid KeyCheckoutId,
    JsonElement ReturnDetail);