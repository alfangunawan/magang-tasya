using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.KeyCheckout.TabPanels;

public partial class KeyCheckoutViewTabPanel : ComponentBase
{
    [Inject] ILogger<KeyCheckoutViewTabPanel> Logger { get; init; } = default!;
    [Inject] SiteKeyCheckoutHandler SiteKeyCheckoutHandler { get; init; } = default!;

    private EditContext _editContext = default!;
    private KeyCheckoutViewForm _keyCheckoutViewForm = new KeyCheckoutViewForm();

    private bool _hasSearched;

    private SiteKeyCheckoutDetailDto? _checkoutOrder;

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
    }

    private async Task GetSiteKeyCheckoutDetailAsync()
    {
        _hasSearched = true;

        var result = await SiteKeyCheckoutHandler
            .GetSiteKeyCheckoutDetailAsync(_keyCheckoutViewForm.Email, _keyCheckoutViewForm.CheckoutNumber);

        result.Match(
            onSuccess: keyCheckout =>
            {
                _checkoutOrder = keyCheckout;
            },
            onError: error =>
            {
                Logger.LogError("Request not found");

                _checkoutOrder = null;
            });
    }

    public void ResetForm()
    {
        _hasSearched = false;

        _keyCheckoutViewForm = new KeyCheckoutViewForm();
        _editContext = new EditContext(_keyCheckoutViewForm);
    }
}