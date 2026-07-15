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

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.KeyCheckout.TabPanels;

public partial class KeyCheckoutListTabPanel : ComponentBase
{
    [Parameter] public bool HasElevatedPrivilege { get; set; }

    [Inject] WhoIAm WhoIAm { get; set; } = default!;
    [Inject] SiteKeyCheckoutHandler SiteKeyCheckoutHandler { get; set; } = default!;
    [Inject] ManageTaskStateService ManageTaskStateService { get; init; } = default!;

    private HxGrid<SiteKeyCheckoutDetailDto>? _grid;
    private int _pageSize = 8;
    private IReadOnlyList<int> _pageSizes = [8, 15, 25];
    private IReadOnlyList<SiteKeyCheckoutDetailDto>? _currentData;

    private KeyCheckoutFilterForm _filterForm = new();
    private List<string> _statusSelected = [];

    // private IReadOnlyList<SiteKeyCheckoutDetailDto> _orders = [];
    private SiteKeyCheckoutDetailDto? _selectedOrder;

    protected override void OnInitialized()
    {
        ManageTaskStateService.OnTaskUpdated += RefreshGridAsync;
    }

    public void Dispose()
    {
        ManageTaskStateService.OnTaskUpdated -= RefreshGridAsync;
    }

    private async Task<GridDataProviderResult<SiteKeyCheckoutDetailDto>> GetGridData(
        GridDataProviderRequest<SiteKeyCheckoutDetailDto> request)
    {
        if (!HasElevatedPrivilege)
        {
            _filterForm.ApplicantEmail = await WhoIAm.GetMyEmailAsync();
        }

        KeyCheckoutFilter filter = _filterForm.GetKeyCheckoutFilter();

        Either<IError, PagedResult<SiteKeyCheckoutDetailDto>> result = await SiteKeyCheckoutHandler
            .GetAllSiteKeyCheckoutDetailAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: order =>
            {
                _currentData = order.Items;

                return new GridDataProviderResult<SiteKeyCheckoutDetailDto>
                {
                    Data = order.Items,
                    TotalCount = order.TotalCount
                };
            },
            onError: _ =>
            {
                return new GridDataProviderResult<SiteKeyCheckoutDetailDto>
                {
                    Data = [],
                    TotalCount = 0
                };
            }
        );
    }

    private Task OnSelectedOrderAsync(SiteKeyCheckoutDetailDto value)
    {
        _selectedOrder = value;
        return Task.CompletedTask;
    }

    private async Task RefreshGridAsync()
    {
        if (_grid is null)
            return;

        Guid? selectedOrderId = _selectedOrder?.Id;

        await _grid.RefreshDataAsync();

        if (selectedOrderId.HasValue)
        {
            _selectedOrder = _currentData?
                .FirstOrDefault(x => x.Id == selectedOrderId.Value);
        }

        await InvokeAsync(StateHasChanged);
        StateHasChanged();
    }

    private async Task ResetFilterAsync()
    {
        _filterForm = new KeyCheckoutFilterForm();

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
}