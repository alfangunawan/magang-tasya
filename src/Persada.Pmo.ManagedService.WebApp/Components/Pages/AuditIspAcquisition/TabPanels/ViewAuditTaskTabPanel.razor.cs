using AliasTopan.EitherPattern;
using Havit;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Common;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Entities;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Models.Filters;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Models.Forms.Filter;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition.TabPanels;

public partial class ViewAuditTaskTabPanel : ComponentBase
{
    [Inject] TaskHandler TaskHandler { get; init; } = default!;
    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; init; } = default!;

    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];

    private HxGrid<TaskDetailDto>? _grid;
    private IReadOnlyList<IspAcquisition> _ispAcquisition = default!;
    private TaskDetailDto? _selectedTaskDetail = default!;
    private IReadOnlyList<DeviceAuditDetailDto> _deviceAudits = [];

    private HxModal? _modalFilter = default!;
    private TaskFormFilter _taskFormFilter = new();

    protected override async Task OnInitializedAsync()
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

    private async Task OnSelectedTaskDetail(TaskDetailDto? taskDetail)
    {
        if (taskDetail is null)
        {
            _selectedTaskDetail = null;
            _deviceAudits = [];
            return;
        }

        _selectedTaskDetail = taskDetail;

        Either<IError, IReadOnlyList<DeviceAuditDetailDto>> result = await IspAcquisitionHandler
            .GetDeviceAuditsByTaskIdAsync(_selectedTaskDetail.Id);

        result.Match(
            onSuccess: deviceAudits =>
            {
                _deviceAudits = deviceAudits;
                _selectedTaskDetail.DeviceAudits = deviceAudits;
            },
            onError: error =>
            {

            });
    }

    private async Task OnFilterCreatedAtRangeChangedAsync(DateTimeRange value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.CreatedAtRange = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterStatusChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.Status = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterPriorityChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.Priority = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIdTaskChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.IdTask = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterIspNameChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.IspName = value;
        await _grid.RefreshDataAsync();
    }

    private async Task OnFilterAuditAreaChangedAsync(string value)
    {
        if (_grid is null)
            return;

        _taskFormFilter.AuditArea = value;
        await _grid.RefreshDataAsync();
    }

    private async Task ResetFilterAsync()
    {
        if (_grid is null)
            return;

        _taskFormFilter = new TaskFormFilter();
        await _grid.RefreshDataAsync();
    }

    private async Task<GridDataProviderResult<TaskDetailDto>> GetGridData(
        GridDataProviderRequest<TaskDetailDto> request)
    {
        TaskFilter filter = _taskFormFilter.GetTaskFilter(
            FilterTaskType.AuditIspAcquisition
        );

        Either<IError, PagedResult<TaskDetailDto>> result =
            await TaskHandler.GetTaskDetailsAsync(
                filter: filter,
                skip: request.StartIndex,
                take: request.Count ?? 0);

        return result.Match(
            onSuccess: pagedResult =>
            {
                return new GridDataProviderResult<TaskDetailDto>
                {
                    Data = pagedResult.Items,
                    TotalCount = pagedResult.TotalCount
                };
            },
            onError: _ => new GridDataProviderResult<TaskDetailDto>
            {
                Data = [],
                TotalCount = 0
            });
    }

    private async Task SetCreatedAtFilterLast3Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _taskFormFilter.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-2).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetCreatedAtFilterThisWeek()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();
        int weekOffset = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;

        DateTime startOfWeek = today.AddDays(-weekOffset).DateTime;
        DateTime endOfWeek = startOfWeek.AddDays(6);

        _taskFormFilter.CreatedAtRange = new DateTimeRange
        {
            StartDate = startOfWeek,
            EndDate = endOfWeek
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task SetCreatedAtLastFilter30Days()
    {
        DateTimeOffset today = DateTimeOffset.UtcNow.JakartaToday();

        _taskFormFilter.CreatedAtRange = new DateTimeRange
        {
            StartDate = today.AddDays(-29).DateTime,
            EndDate = today.DateTime
        };

        if (_grid is not null)
            await _grid.RefreshDataAsync();
    }

    private async Task ShowModalFilterAsync()
    {
        if (_modalFilter is null)
            return;

        await _modalFilter.ShowAsync();
    }

    private string GetStatusIcon(string status)
    {
        return status switch
        {
            "pending" => "bi bi-clock",
            "in_progress" => "bi bi-arrow-repeat",
            "completed" => "bi bi-check-circle",
            "cancelled" => "bi bi-x-circle",
            _ => "bi bi-question-circle"
        };
    }

    private string FormatStatus(string status)
    {
        return status switch
        {
            "pending" => "Pending",
            "in_progress" => "In Progress",
            "completed" => "Completed",
            "cancelled" => "Cancelled",
            _ => status
        };
    }
}