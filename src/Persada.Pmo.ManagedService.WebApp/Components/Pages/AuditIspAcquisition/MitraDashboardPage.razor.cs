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
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.AuditIspAcquisition;

public partial class MitraDashboardPage : ComponentBase
{
    [Inject] TaskHandler TaskHandler { get; init; } = default!;
    [Inject] IspAcquisitionHandler IspAcquisitionHandler { get; init; } = default!;
    [Inject] WhoIAm WhoIAm { get; set; } = default!;

    private int _pageSize = 5;
    private readonly List<int> _pageSizes = [5, 10, 25];

    private HxGrid<TaskDetailDto>? _grid;
    private TaskDetailDto? _selectedTaskDetail = default!;
    private IReadOnlyList<DeviceAuditDetailDto> _deviceAudits = [];

    private HxModal? _modalFilter = default!;
    private TaskFormFilter _taskFormFilter = new();

    private Guid? _refId;
    private string? _username;

    protected override async Task OnInitializedAsync()
    {
        _refId = await WhoIAm.GetRefIdAsync();
        _username = await WhoIAm.GetMyNameAsync();

        if(_refId is null)
            _refId = Guid.Empty;

        Either<IError, IReadOnlyList<IspAcquisitionArea>> result = await IspAcquisitionHandler
            .GetIspAcquisitionAreasAsync(_refId.Value);

        result.Match(
            onSuccess: area =>
            {
                _taskFormFilter.AuditAreaIds = area.Select(x => x.Id)
                    .ToArray();
            },
            onError: _ =>
            {

            }
        );

        if(_grid is null)
            return;

        await _grid.RefreshDataAsync();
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

    private async Task<GridDataProviderResult<TaskDetailDto>> GetGridData(
        GridDataProviderRequest<TaskDetailDto> request)
    {
        if(_taskFormFilter.AuditAreaIds is null)
            return new GridDataProviderResult<TaskDetailDto>
            {
                Data = [],
                TotalCount = 0
            };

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