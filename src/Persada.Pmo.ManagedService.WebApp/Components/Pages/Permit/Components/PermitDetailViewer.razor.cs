using AliasTopan.EitherPattern;
using Havit.Blazor.Components.Web;
using Havit.Blazor.Components.Web.Bootstrap;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.Core.Services;
using Persada.Pmo.ManagedService.WebApp.Extensions;
using Persada.Pmo.ManagedService.WebApp.Security;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.Permit.Components;

public partial class PermitDetailViewer : ComponentBase
{
    [Parameter] public SitePermitDetailDto PermitDetail { get; set; } = default!;
    [Parameter] public EventCallback OnActionSuccess { get; set; }
    [Parameter] public bool IsApproval { get; set; } = false;

    [Inject] IConfiguration Configuration { get; init; } = default!;
    [Inject] IJSRuntime JS { get; init; } = default!;
    [Inject] ILogger<PermitDetailViewer> Logger { get; init; } = default!;
    [Inject] IHxMessengerService HxMessenger { get; init; } = default!;
    [Inject] SitePermitHandler SitePermitHandler { get; init; } = default!;
    [Inject] PermitDocumentPdfService PermitDocumentPdfService { get; init; } = default!;
    [Inject] WhoIAm WhoIAm { get; init; } = default!;

    private Guid _userId = Guid.Empty;
    private bool _hasElevatedPrivilege = false;

    protected override async Task OnInitializedAsync()
    {
        Guid userId = await WhoIAm.GetUserAccountIdAsync();

        Task<bool>[] tasks = new[]
        {
            WhoIAm.AmIDeveloper(),
            WhoIAm.AmIManager(),
            WhoIAm.AmIAdmin(),
            //TODO: need refactor SPV shouldn't have elevated privilege
            WhoIAm.AmISupervisor() 
        };

        bool[] results = await Task.WhenAll(tasks);

        _hasElevatedPrivilege = results.Any(access => access);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        _userId = await WhoIAm.GetUserAccountIdAsync();
    }

    private async Task ApproveAsync()
    {
        if (PermitDetail is null)
            return;

        Either<IError, Success> result = await SitePermitHandler.ApprovePermitAsync(
            permitId: PermitDetail.Id,
            assessorId: _userId);

        result.Match(
            onSuccess: async _ =>
            {
                HxMessenger.AddInformation(
                    "Permit Approved",
                    $"Permit {PermitDetail.PermitNumber} has been approved successfully.");

                if (OnActionSuccess.HasDelegate)
                    await OnActionSuccess.InvokeAsync();
            },
            onError: error =>
            {
                HxMessenger.AddError(
                    "Approve Failed",
                    error.Detail);

            });

        await CloseModalAsync();
    }

    private async Task RejectAsync()
    {
        if (PermitDetail is null)
            return;

        Either<IError, Success> result = await SitePermitHandler.RejectPermitAsync(
            permitId: PermitDetail.Id,
            assessorId: _userId);

        result.Match(
            onSuccess: async _ =>
            {
                HxMessenger.AddInformation(
                    "Success",
                    $"Permit {PermitDetail.PermitNumber} rejected successfully.");

                if (OnActionSuccess.HasDelegate)
                    await OnActionSuccess.InvokeAsync();
            },
            onError: error =>
            {
                HxMessenger.AddError(
                    "Reject Failed",
                    error.Detail);
            });

        await CloseModalAsync();
    }

    private async Task CancelAsync()
    {
        if (PermitDetail is null)
            return;

        Either<IError, Success> result = await SitePermitHandler.CancelPermitAsync(
            permitId: PermitDetail.Id);

        result.Match(
            onSuccess: async _ =>
            {
                HxMessenger.AddInformation(
                    "Success",
                    $"Permit {PermitDetail.PermitNumber} cancelled successfully.");

                if (OnActionSuccess.HasDelegate)
                    await OnActionSuccess.InvokeAsync();
            },
            onError: error =>
            {
                HxMessenger.AddError(
                    "Cancel Failed",
                    error.Detail);
            });

        await CloseModalAsync();
    }

    private async Task GeneratePermitPdfAsync()
    {
        if(PermitDetail is null)
            return;

        try
        {
            byte[] permit = await PermitDocumentPdfService.GeneratePermitPdfAsync(PermitDetail);
            string filename = PermitDetail.GetPermitNumberFormatted();

            await JS.DownloadPdfAsync(permit, $"{filename}.pdf");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating PDF: {ex.Message}");
        }
    }
}