using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;
using Persada.Pmo.ManagedService.WebApp.Security;
using Persada.Pmo.ManagedService.WebApp.Services;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.SmartLockTokenCheckout.TabPanels;

public partial class SmartLockTokenCheckoutListTabPanel : ComponentBase
{
    [Parameter] public bool HasElevatedPrivilege { get; set; }

    [Inject] WhoIAm WhoIAm { get; init; } = default!;
    [Inject] SiteSmartLockTokenCheckoutHandler SiteSmartLockTokenCheckoutHandler { get; init; } = default!;

    private HxGrid<SiteSmartLockTokenCheckoutDetailDto>? _grid;
    private int _pageSize = 8;
    private IReadOnlyList<int> _pageSizes = [8, 15, 25];
    private IReadOnlyList<SiteSmartLockTokenCheckoutDetailDto> _currentItems = [];

    private SmartLockTokenCheckoutFilterForm _filterForm = new();
    private List<string> _statusSelected = [];

    private SiteSmartLockTokenCheckoutDetailDto? _selectedCheckoutDetail;

    protected override void OnInitialized()
    {

    }

    private async Task<GridDataProviderResult<SiteSmartLockTokenCheckoutDetailDto>> GetGridData(
        GridDataProviderRequest<SiteSmartLockTokenCheckoutDetailDto> request)
    {
        if(!HasElevatedPrivilege)
        {
            _filterForm.ApplicantEmail = await WhoIAm.GetMyEmailAsync();
        }

        SmartLockTokenCheckoutFilter filter = _filterForm.GetSmartLockTokenCheckoutFilter();

        Either<IError, PagedResult<SiteSmartLockTokenCheckoutDetailDto>> result = await SiteSmartLockTokenCheckoutHandler
            .GetAllSiteKeyCheckoutDetailsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: order =>
            {
                _currentItems = order.Items;

                return new GridDataProviderResult<SiteSmartLockTokenCheckoutDetailDto>
                {
                    Data = order.Items,
                    TotalCount = order.TotalCount
                };
            },
            onError: _ =>
            {
                _currentItems = [];

                return new GridDataProviderResult<SiteSmartLockTokenCheckoutDetailDto>
                {
                    Data = [],
                    TotalCount = 0
                };
            }
        );
    }

    private Task OnSelectedOrderAsync(SiteSmartLockTokenCheckoutDetailDto value)
    {
        _selectedCheckoutDetail = value;
        return Task.CompletedTask;
    }

    public async Task RefreshGridAsync()
    {
        if (_grid is null)
            return;

        Guid? selectedId = _selectedCheckoutDetail?.Id;

        await _grid.RefreshDataAsync();

        if (selectedId.HasValue)
        {
            _selectedCheckoutDetail = _currentItems
                .FirstOrDefault(x => x.Id == selectedId.Value);
        }

        await InvokeAsync(StateHasChanged);
    }
    private async Task ResetFilterAsync()
    {
        _filterForm = new SmartLockTokenCheckoutFilterForm();

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterCheckoutNumberChangedAsync(string value)
    {
        _filterForm.CheckoutNumber = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterPermitNumberChangedAsync(string value)
    {
        _filterForm.PermitNumber = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterApplicantNameChangedAsync(string value)
    {
        _filterForm.ApplicantName = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterApplicantEmailChangedAsync(string value)
    {
        _filterForm.ApplicantEmail = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStatusChangedAsync(List<string> value)
    {
        _statusSelected = value;

        _filterForm.RequestStatus = value.ToArray();

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task OnFilterEvidenceChangedAsync(string value)
    {
        _filterForm.Evidence = value;

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }
}