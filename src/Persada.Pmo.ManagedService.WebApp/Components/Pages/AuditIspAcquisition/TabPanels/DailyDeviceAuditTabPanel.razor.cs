using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition.TabPanels;

public partial class DailyDeviceAuditTabPanel : ComponentBase
{
    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; set; } = default!;

    private HxGrid<DeviceAuditDetailDto>? _grid;

    private int _pageSize = 10;
    private readonly List<int> _pageSizes = [10, 25, 50];

    private int _numberCurrentData = 0;
    private IReadOnlyList<DeviceAuditDetailDto>? _totalAudits;
    private DeviceAuditDetailDto? _selectedDevice;
    private int _totalOdpOdc;
    private int? _deviceTagged;

    private IReadOnlyList<IspAcquisition> _ispAcquisition = default!;
    private DailyDeviceAuditFilterForm _filterForm = new();

    protected override async Task OnInitializedAsync()
    {
        await GetIspOption();
        await ResetFilterAsync();
        await GetBadgeCount();

        if(_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task<GridDataProviderResult<DeviceAuditDetailDto>> GetGridData(
        GridDataProviderRequest<DeviceAuditDetailDto> request)
    {
        DeviceAuditFilter filter = _filterForm!.GetFilter();

        Either<IError, PagedResult<DeviceAuditDetailDto>> result = await IspAcquisitionHandler
            .GetDeviceAuditsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: audits =>
            {
                _numberCurrentData = audits.TotalCount;

                return new GridDataProviderResult<DeviceAuditDetailDto>
                {
                    Data = audits.Items,
                    TotalCount = audits.TotalCount
                };
            },
            onError: _ => new GridDataProviderResult<DeviceAuditDetailDto>
            {
                Data = [],
                TotalCount = 0
            }
        );
    }

    private async Task OnSelectedDeviceAuditAsync(DeviceAuditDetailDto value)
    {
        _selectedDevice = value;

        if (_modalAudit is not null)
            await _modalAudit.ShowAsync();
    }

    private async Task OnHideModalAsync()
    {
        _selectedDevice = null;

        await InvokeAsync(StateHasChanged);

        if (_modalAudit is not null)
            await _modalAudit.HideAsync();
    }

    private async Task<AutosuggestDataProviderResult<IspAcquisition>> ProvideSuggestions(AutosuggestDataProviderRequest request)
    {
        IEnumerable<IspAcquisition> Suggestion;
        if (request.UserInput?.Length > 0)
        {
            Suggestion = _ispAcquisition
                .Where(isp =>
                isp.IspName.Contains(
                    request.UserInput,
                    StringComparison.OrdinalIgnoreCase))
                .ToArray();

            return new AutosuggestDataProviderResult<IspAcquisition> { Data = Suggestion };
        }

        Suggestion = _ispAcquisition
            .Take(10)
            .ToArray();
        return new AutosuggestDataProviderResult<IspAcquisition>() { Data = Suggestion };
    }

    private Task<IspAcquisition?> ResolveIspFromValue(string value)
    {
        IspAcquisition? result = _ispAcquisition
            .FirstOrDefault(x => x.IspName == value);

        return Task.FromResult(result);
    }

    private async Task OnDateFilterChangedAsync(DateTime? value)
    {
        if (_grid is null)
            return;

        _filterForm.CreatedAt = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIspNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.IspName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnAreaNameFilterChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.AreaName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnRfidFilterChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _filterForm.RfidFilter = value;
        await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        _filterForm = new DailyDeviceAuditFilterForm{
            CreatedAt = DateTimeOffset.UtcNow.JakartaToday().DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task GetIspOption()
    {
        Either<IError, IReadOnlyList<IspAcquisition>>? ipsAcquisition = await IspAcquisitionHandler
                .GetIspAcquisitionsAsync();

        ipsAcquisition.Match(
            onSuccess: isp =>
            {
                _ispAcquisition = isp.ToList();
            },
            onError: _ =>
            {

            }
        );
    }

    private async Task GetBadgeCount()
    {
        DeviceAuditFilter filter = new DeviceAuditFilter(
            CreatedAt: null,
            AreaName: null,
            IspName: null,
            RfidFilter: false
        );

       Either<IError, PagedResult<DeviceAuditDetailDto>> result = await IspAcquisitionHandler
            .GetDeviceAuditsAsync(
                filter: filter,
                skip: 0,
                take: int.MaxValue);

        result.Match(
            onSuccess: r =>
            {
                _totalAudits = r.Items;

                var auditDetails = _totalAudits
                    .Select(x => new
                    {
                        Audit = x,
                        Detail = x.GetAuditDetails()
                    })
                    .ToList();

                _totalOdpOdc = auditDetails.Count(x =>
                    x.Audit.DeviceCategory?.Equals("ODP", StringComparison.OrdinalIgnoreCase) == true ||
                    x.Audit.DeviceCategory?.Equals("ODC", StringComparison.OrdinalIgnoreCase) == true
                );

                _deviceTagged = auditDetails
                    .Count(x =>
                        (x.Audit.DeviceCategory?.Equals("ODP", StringComparison.OrdinalIgnoreCase) == true ||
                        x.Audit.DeviceCategory?.Equals("ODC", StringComparison.OrdinalIgnoreCase) == true)
                        &&
                        !string.IsNullOrWhiteSpace(x.Detail?.AdditionalInfo?.RfidNumber)
                    );
            },
            onError: _ =>
            {

            }
        );
    }
}