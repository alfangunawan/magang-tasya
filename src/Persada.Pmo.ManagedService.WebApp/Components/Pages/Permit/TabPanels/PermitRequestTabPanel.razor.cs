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
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Security;
using Persada.Pmo.ManagedService.WebApp.Services;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit.TabPanels;

public partial class PermitRequestTabPanel : ComponentBase
{
    [Inject] ILogger<PermitRequestTabPanel> Logger { get; init; } = default!;
    [Inject] IConfiguration Configuration { get; init; } = default!;
    [Inject] IJSRuntime JS { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] QRCodeService QRCodeService { get; init; } = default!;
    [Inject] SiteHandler SiteHandler { get; init; } = default!;
    [Inject] SitePermitHandler SitePermitHandler { get; init; } = default!;
    [Inject] WhoIAm WhoIAm { get; init; } = default!;
    [Inject] ManageTaskStateService ManageTaskStateService { get; init; } = default!;

    private EditContext _editContext = default!;
    private PermitRequestForm _requestForm = default!;

    private IReadOnlyList<SiteDetailDto> _siteOption = default!;
    private IReadOnlyList<string> _permitCategoryOptions = default!;
    private SiteDetailDto? _selectedSite;
    private IReadOnlyList<SitePermitApprovalSchema> _permitApprovalSchemas = [];

    private SitePermitDetailDto? _createdRequest;
    private (string? FullName, string? Email, string? PhoneNumber, bool IsTechnician) _userInfo;

    protected override async Task OnInitializedAsync()
    {
        _userInfo = (
            await WhoIAm.GetMyNameAsync(),
            await WhoIAm.GetMyEmailAsync(),
            await WhoIAm.GetMyPhoneNumberAsync(),
            await WhoIAm.AmIFm()
        );

        ResetForm(_userInfo);

        Task[] tasks =
        [
            GetSiteOptionAsync(),
            GetSitePermitCategoryOptionAsync(),
            GetPermitApprovalSchemasAsync()
        ];

        await Task.WhenAll(tasks);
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

            });
    }

    private async Task GetSitePermitCategoryOptionAsync()
    {
        Either<IError, IReadOnlyList<string>> result = await SitePermitHandler
            .GetSitePermitCategoryAsync();

        result.Match(
            onSuccess: categories =>
            {
                _permitCategoryOptions = categories;   
            },
            onError: _ =>
            {
                
            }
        );
    }

    private bool IsPermitCategoryDisabled(string category)
    {
        return !_userInfo.IsTechnician && category == "ms_persada";
    }

    public async Task GetPermitApprovalSchemasAsync()
    {
        Either<IError, IReadOnlyList<SitePermitApprovalSchema>> result = await SitePermitHandler
            .GetPermitApprovalSchemaAsync();

        result.Match(
            onSuccess: schemas =>
            {
                _permitApprovalSchemas = schemas;
            },
            onError: _ =>
            {

            });
    }

    private async Task<SearchBoxDataProviderResult<SiteDetailDto>> ProvideSuggestions(
        SearchBoxDataProviderRequest request)
    {
        IEnumerable<SiteDetailDto> Suggestion;

        if (request.UserInput.IsNotEmptyString())
        {
            Suggestion = _siteOption
                .Where(site =>
                    (site.SiteName != null && site.SiteName.Contains(request.UserInput, StringComparison.OrdinalIgnoreCase)) ||
                    (site.SiteId != null && site.SiteId.Contains(request.UserInput, StringComparison.OrdinalIgnoreCase))
                )
                .ToArray();

            return new SearchBoxDataProviderResult<SiteDetailDto>
            {
                Data = Suggestion
            };
        }

        Suggestion = _siteOption
            .Take(10)
            .ToArray();

        return new SearchBoxDataProviderResult<SiteDetailDto>() { Data = Suggestion };
    }

    private void OnSiteChanged(SiteDetailDto? value)
    {
        _selectedSite = value;

        if (value is not null)
            _requestForm.SetSiteDetail(value);
    }

    private void ResetForm((string? FullName, string? Email, string? PhoneNumber, bool IsTechnician) userInfo)
    {
        _requestForm = new PermitRequestForm()
        {
            FullName = userInfo.FullName ?? string.Empty,
            Email = userInfo.Email ?? string.Empty,
            PhoneNumber = userInfo.PhoneNumber ?? string.Empty
        };

        _editContext = new EditContext(_requestForm);
        _selectedSite = null;
        _isSubmitted = false;
    }

    private async Task CreateRequestAsync()
    {
        if (_selectedSite is null)
            return;

        try
        {
            await _requestForm.ResolveApprovalLineAsync(
                siteDetail: _selectedSite,
                approvalSchemas: _permitApprovalSchemas,
                hasFmScope: _userInfo.IsTechnician);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex.Message);
            return;
        }

        (SitePermitApplicant Applicant, SitePermit PermitRequest) = _requestForm
            .CreatePermitRequest();

        Either<IError, SitePermitDetailDto> result = await SitePermitHandler
            .AddSitePermitAsync(Applicant, PermitRequest);

        result.Match(
            onSuccess: async permit =>
            {
                _createdRequest = permit;

                await ManageTaskStateService.NotifyTaskUpdated();

                if (_modalSuccess is not null)
                {
                    await _modalSuccess.ShowAsync();

                    await InvokeAsync(StateHasChanged);
                    await Task.Delay(500);
                    await DownloadPermitReceiptAsync();
                }

                ResetForm(_userInfo);
            },
            onError: error =>
            {
                HxMessenger.AddError(
                    "Create Request Failed",
                    error.Detail);
            });

        await HideModalConfirmationAsync();

        _isDataCorrect = false;
    }

    private async Task DownloadPermitReceiptAsync()
    {
        if (_createdRequest is null)
            return;

        await JS.InvokeVoidAsync(
            "downloadReceiptImage",
            "success-receipt",
            $"receipt-{_createdRequest.PermitNumber}.png");
    }
}