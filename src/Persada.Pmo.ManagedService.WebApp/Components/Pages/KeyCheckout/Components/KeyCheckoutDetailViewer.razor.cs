using AliasTopan.EitherPattern;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.KeyCheckout.Components;

public partial class KeyCheckoutDetailViewer : ComponentBase
{
    [Parameter] public SiteKeyCheckoutDetailDto CheckoutOrder { get; set; } = default!;
    [Parameter] public EventCallback OnSubmitted { get; set; }

    [Inject] WhoIAm WhoIAm { get; set; } = default!;
    [Inject] SiteKeyCheckoutHandler SiteKeyCheckoutHandler { get; set; } = default!;

    private bool _isDeveloper = false;

    private bool IsComponentReady()
        => CheckoutOrder is not null;

    protected override async Task OnInitializedAsync()
    {
        _isDeveloper = await WhoIAm.AmIDeveloper();
    }

    private async Task RejectRequestAsync()
    {
        if (!IsComponentReady())
            return;

        Either<IError, Success> result = await SiteKeyCheckoutHandler
            .UpdateOnCheckoutRejectedAsync(CheckoutOrder.Id);

        await result.Match(
            onSuccess: async _ =>
            {
                await OnAfterSuccessSubmittedAsync("rejected");
            },
            onError: _ =>
            {
                return Task.CompletedTask;
            }
        );
    }

    private async Task CancelledRequestAsync()
    {
        if (!IsComponentReady())
            return;

        Either<IError, Success> result = await SiteKeyCheckoutHandler
            .UpdateOnCheckoutCancelledAsync(CheckoutOrder.Id);

        await result.Match(
            onSuccess: async _ =>
            {
                await OnAfterSuccessSubmittedAsync("cancelled");
            },
            onError: _ =>
            {
                return Task.CompletedTask;
            }
        );
    }

    private async Task OnAfterSuccessSubmittedAsync(string status)
    {
        CheckoutOrder.Status = status;
        CheckoutOrder.UpdatedAt = DateTimeOffset.Now;

        await OnSubmitted.InvokeAsync();

        if(_modalConfirmation is null)
            return;

        await _modalConfirmation.HideAsync();
    }
}