using AliasTopan.EitherPattern;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.SmartLockTokenCheckout.TabPanels;

public partial class SmartLockTokenCheckoutViewerTabPanel : ComponentBase
{
    [Inject] ILogger<SmartLockTokenCheckoutViewerTabPanel> Logger { get; init; } = default!;
    [Inject] SiteSmartLockTokenCheckoutHandler SiteSmartLockTokenCheckoutHandler { get; init; } = default!;

    private EditContext _editContext = default!;
    private SmartLockTokenCheckoutViewForm _smartLockTokenCheckoutViewForm = new SmartLockTokenCheckoutViewForm();

    private bool _hasSearched;

    private SiteSmartLockTokenCheckoutDetailDto? _smartLockTokenCheckout;

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
    }

    private async Task GetSiteKeyCheckoutDetailAsync()
    {
        _hasSearched = true;

        Either<IError, SiteSmartLockTokenCheckoutDetailDto?> result = await SiteSmartLockTokenCheckoutHandler
            .GetSiteSmartLockTokenCheckoutDetailAsync(
                _smartLockTokenCheckoutViewForm.Email,
                _smartLockTokenCheckoutViewForm.CheckoutNumber);

        result.Match(
            onSuccess: keyCheckout =>
            {
                _smartLockTokenCheckout = keyCheckout;
                Logger.LogInformation($"{_smartLockTokenCheckout?.CheckoutNumber}");
            },
            onError: error =>
            {
                Logger.LogError("Request not found");

                _smartLockTokenCheckout = null;
            });
    }

    public void ResetForm()
    {
        _hasSearched = false;

        _smartLockTokenCheckoutViewForm = new SmartLockTokenCheckoutViewForm();
        _editContext = new EditContext(_smartLockTokenCheckoutViewForm);
    }
}