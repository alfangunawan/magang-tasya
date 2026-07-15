using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Services;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.SmartLockTokenCheckout.TabPanels;

public partial class SmartLockTokenCheckoutRequestTabPanel : ComponentBase
{
    [Parameter] public EventCallback OnRequestcreated { get; set; }

    [Inject] ILogger<SmartLockTokenCheckoutRequestTabPanel> Logger { get; init; } = default!;
    [Inject] IJSRuntime JS { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] SiteHandler SiteHandler { get; init; } = default!;
    [Inject] SitePermitHandler SitePermitHandler { get; init; } = default!;
    [Inject] SiteSmartLockTokenCheckoutHandler SiteSmartLockTokenCheckoutHandler { get; init; } = default!;
    [Inject] ManageTaskStateService ManageTaskStateService { get; init; } = default!;

    private EditContext _editContext = default!;
    private SmartLockTokenCheckoutRequestForm _requestForm = default!;
    private string _lastSearchPermit = string.Empty;

    private SitePermitDetailDto? _permit = default!;
    private IReadOnlyList<SiteDetailDto> _siteOption = default!;
    private SiteDetailDto? _selectedSite;
    private SiteSmartLockTokenCheckout? _createdRequest;

    protected override async Task OnInitializedAsync()
    {
        ResetForm();
        await GetSiteOptionAsync();
    }

    private async Task GetSiteOptionAsync()
    {
        Either<IError, IReadOnlyList<SiteDetailDto>> result = await SiteHandler
            .GetAllSiteDetailsAsync();

        result.Match(
            onSuccess: sites =>
            {
                _siteOption = sites;
            },
            onError: _ =>
            {

            }
        );
    }

    private async Task GetPermitAsync()
    {
        _hasSearchPermit = true;

        Either<IError, SitePermitDetailDto?> result = await SitePermitHandler
            .GetSitePermitDetailByPermitNumberAsync(_requestForm.PermitNumber);

        result.Match(
            onSuccess: permit =>
            {
                if (permit is null)
                    Logger.LogWarning("404 - permit not found");
                else
                {
                    _permit = permit;

                    SiteDetailDto? site = _siteOption
                        .FirstOrDefault(x => x.SiteId == _permit.SiteId);

                    _lastSearchPermit = _requestForm.PermitNumber;

                    _requestForm = new SmartLockTokenCheckoutRequestForm
                    {
                        PermitId = _permit.Id,
                        SiteId = _permit.SiteId,
                        FullName = _permit.FullName,
                        Nik = _permit.Nik,
                        Email = _permit.Email,
                        PhoneNumber = _permit.PhoneNumber,
                        CompanyName = _permit.CompanyName,
                        KtpPhoto = _permit.KtpPhoto
                    };

                    OnSiteChanged(site);

                    _editContext = new EditContext(_requestForm);
                }
            },
            onError: error =>
            {
                Logger.LogError($"{error.Detail}");
            });
    }

    private void OnSiteChanged(SiteDetailDto? value)
    {
        _selectedSite = value;

        if (value is not null)
            _requestForm.SetSiteDetail(value);
    }

    private void ResetForm()
    {
        _requestForm = new SmartLockTokenCheckoutRequestForm();
        _editContext = new EditContext(_requestForm);
        _selectedSite = null;
        _permit = null;
        _isSubmitted = false;
    }

    private async Task CreateRequestAsync()
    {
        SiteSmartLockTokenCheckout checkoutRequest =
            _requestForm.CreateSiteSmartLockTokenCheckout();

        Either<IError, SiteSmartLockTokenCheckout> result =
            await SiteSmartLockTokenCheckoutHandler
                .AddSiteTokenCheckoutAsync(checkoutRequest);

        await result.Match(
            async onSuccess =>
            {
                _createdRequest = onSuccess;

                await ManageTaskStateService.NotifyTaskUpdated();

                if (_modalSuccess is not null)
                {
                    await _modalSuccess.ShowAsync();

                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(500);
                    await DownloadReceiptAsync();
                }

                await OnRequestcreated.InvokeAsync();
            },
            error =>
            {
                HxMessenger.AddError(
                    "Failed",
                    $"Failed to send key checkout. {error.Title}.");

                return Task.CompletedTask;
            });

        await HideModalConfirmationAsync();

        _isDataCorrect = false;
    }

    private async Task DownloadReceiptAsync()
    {
        if (_createdRequest is null)
            return;

        await JS.InvokeVoidAsync(
            "downloadReceiptImage",
            "success-receipt",
            $"receipt-{_createdRequest.CheckoutNumber}.png");
    }
}