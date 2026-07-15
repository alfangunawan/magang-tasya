using System.Text.Json;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.OnKeyCheckout;

public record OnKeyCheckoutRequest(
    Guid KeyCheckoutId,
    JsonElement CheckoutDetail);