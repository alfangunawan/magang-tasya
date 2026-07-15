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

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.KeyCheckout.TabPanels;

public sealed partial class KeyCheckoutRequestTabPanel : ComponentBase
{
    [Inject] ILogger<KeyCheckoutRequestTabPanel> Logger { get; init; } = default!;
    [Inject] IJSRuntime JS { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] SiteHandler SiteHandler { get; init; } = default!;
    [Inject] SiteKeyCheckoutHandler SiteKeyCheckoutHandler { get; init; } = default!;
    [Inject] SitePermitHandler SitePermitHandler { get; init; } = default!;
    [Inject] UserAccountHandler UserHandler { get; set; } = default!;
    [Inject] ManageTaskStateService ManageTaskStateService { get; init; } = default!;

    private EditContext _editContext = default!;
    private KeyCheckoutRequestForm _requestForm = default!;
    private string _lastSearchPermit = string.Empty;

    private SitePermitDetailDto? _permit = default!;
    private IReadOnlyList<SiteDetailDto> _siteOption = default!;
    private SiteDetailDto? _selectedSite;
    private SiteKeyCheckout? _createdRequest;
    private List<UserDto> _siteCoordinators = [];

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

                    _requestForm = new KeyCheckoutRequestForm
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

    private void ResetForm()
    {
        _requestForm = new KeyCheckoutRequestForm();
        _editContext = new EditContext(_requestForm);
        _selectedSite = null;
        _permit = null;
    }

    private void OnSiteChanged(SiteDetailDto? value)
    {
        _selectedSite = value;

        if(_selectedSite is not null)
            _requestForm.SetSiteDetail(_selectedSite);
    }

    private async Task CreateRequestAsync()
    {
        SiteKeyCheckout checkoutRequest =
            _requestForm.CreateSiteKeyCheckout();

        Either<IError, SiteKeyCheckout> result =
            await SiteKeyCheckoutHandler
                .AddSiteKeyCheckoutAsync(checkoutRequest);

        await result.Match(
            async onSuccess =>
            {
                _createdRequest = onSuccess;

                await ManageTaskStateService.NotifyTaskUpdated();


                Either<IError, IReadOnlyList<UserDto>> coordinatorResult =
                    await UserHandler.GetUsersByIdsAsync(
                        onSuccess.SiteCoordinators);

                coordinatorResult.Match(
                    onSuccess: users =>
                    {
                        _siteCoordinators = users.ToList();
                    },
                    onError: error =>
                    {
                        Logger.LogWarning(
                            "Failed to load coordinators: {Error}",
                            error.Title);
                    });

                if (_modalSuccess is not null)
                {
                    await _modalSuccess.ShowAsync();

                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(500);
                    await DownloadReceiptAsync();
                }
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

    private DateTime GetMaxReturnDate()
    {
        if (_permit is null)
            return _requestForm.EstCheckoutDate.AddDays(3);

        DateTime maxDuration =
            _requestForm.EstCheckoutDate.AddDays(3);

        DateTime permitExpired =
            _permit.ValidTo.Date;

        return maxDuration <= permitExpired
            ? maxDuration
            : permitExpired;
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