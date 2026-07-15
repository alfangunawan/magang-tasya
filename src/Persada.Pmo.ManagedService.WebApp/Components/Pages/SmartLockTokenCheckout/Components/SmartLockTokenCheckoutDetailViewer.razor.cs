using System.Security.Claims;
using System.Security.Policy;
using AliasTopan.EitherPattern;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Persada.Pmo.ManagedService.Core.Extensions;
using Persada.Pmo.ManagedService.Core.Handlers;
using Persada.Pmo.ManagedService.Core.Models.Dtos;
using Persada.Pmo.ManagedService.Core.Models.Errors;
using Persada.Pmo.ManagedService.WebApp.Models.Forms;
using Persada.Pmo.ManagedService.WebApp.Security;
using RTools_NTS.Util;

namespace Persada.Pmo.ManagedService.WebApp.Components.Pages.SmartLockTokenCheckout.Components;

public partial class SmartLockTokenCheckoutDetailViewer : ComponentBase
{
    [Parameter] public SiteSmartLockTokenCheckoutDetailDto? TokenCheckout { get; set; } = default!;
    [Parameter] public EventCallback OnSubmitted { get; set; }

    [Inject] ILogger<SmartLockTokenCheckoutDetailViewer> Logger { get; set; } = default!;
    [Inject] SiteSmartLockTokenCheckoutHandler SiteSmartLockTokenCheckoutHandler { get; set; } = default!;
    [Inject] WhoIAm WhoIAm { get; init; } = default!;

    private Guid _userId = Guid.Empty;
    private string? _userEmail = default!;
    private bool _canAcknowledgeTC;

    private EditContext _editContext = default!;
    private EvidenceSmartLockTokenCheckoutForm _evidenceForm = new();

    private bool IsComponentReady()
        => TokenCheckout is not null;

    protected override async Task OnInitializedAsync()
    {
        _userEmail = await WhoIAm.GetMyEmailAsync();
        _userId = await WhoIAm.GetUserAccountIdAsync();

        //TODO: consider dev
        _canAcknowledgeTC = await WhoIAm.HasPermissionAsync(RbacPolicy.CanAcknowledgeTC);

        ResetEvidenceForm();
    }

    private bool CanSubmitCheckoutEvidence()
    {
        if (TokenCheckout is null)
            return false;

        if (_userEmail is null)
            return false;

        // Logger.LogWarning($"user email {_userEmail}");
        // Logger.LogWarning($"permit email {TokenCheckout.Email}");
        // Logger.LogWarning($"status {TokenCheckout.Status}");

        if (_userEmail == TokenCheckout.Email && TokenCheckout.CanSubmitCheckoutEvidence())
            return true;
        else
            return false;
    }

    private async Task ApproveRequestAsync()
    {
        if (!IsComponentReady() || TokenCheckout is null)
            return;

        Either<IError, Success> result = await SiteSmartLockTokenCheckoutHandler
            .ApproveSmartLockTokenCheckoutAsync(
                checkoutId: TokenCheckout.Id,
                assessorUserId: _userId);

        await result.Match(
            onSuccess: async _ =>
            {
                await OnAfterSuccessSubmittedAsync("checked_out");
            },
            onError: _ =>
            {
                return Task.CompletedTask;
            }
        );
    }

    private async Task RejectRequestAsync()
    {
        if (!IsComponentReady() || TokenCheckout is null)
            return;

        Either<IError, Success> result = await SiteSmartLockTokenCheckoutHandler
            .RejectSmartLockTokenCheckoutAsync(
                checkoutId: TokenCheckout.Id,
                assessorUserId: _userId);

        await result.Match(
            onSuccess: async _ =>
            {
                await OnAfterSuccessSubmittedAsync("rejected");
            },
            onError: _ =>
            {
                return Task.CompletedTask;
            }
        );
    }

    private async Task CancelledRequestAsync()
    {
        if (!IsComponentReady() || TokenCheckout is null)
            return;

        Either<IError, Success> result = await SiteSmartLockTokenCheckoutHandler
            .CancelSmartLockTokenCheckoutAsync(
                checkoutId: TokenCheckout.Id,
                assessorUserId: _userId);

        await result.Match(
            onSuccess: async _ =>
            {
                await OnAfterSuccessSubmittedAsync("cancelled");
            },
            onError: _ =>
            {
                return Task.CompletedTask;
            }
        );
    }

    private async Task OnAfterSuccessSubmittedAsync(string status)
    {
        if (TokenCheckout is null)
            return;

        TokenCheckout.Status = status;
        TokenCheckout.UpdatedAt = DateTimeOffset.Now;

        await OnSubmitted.InvokeAsync();

        if(_modalConfirmation is not null)
            await _modalConfirmation.HideAsync();

    }

    private void ResetEvidenceForm()
    {
        _evidenceForm = new EvidenceSmartLockTokenCheckoutForm();
        _editContext = new EditContext(_evidenceForm);
    }

    private async Task OnSubmittedEvidencesAsync()
    {
        if (!_editContext.Validate() || TokenCheckout is null)
            return;

        Console.WriteLine($"Evidence1: {_evidenceForm.Evidence1}");
        Console.WriteLine($"Evidence2: {_evidenceForm.Evidence2}");
        Console.WriteLine($"Evidence3: {_evidenceForm.Evidence3}");
        Console.WriteLine($"Evidence4: {_evidenceForm.Evidence4}");

        Either<IError, Success> result = await SiteSmartLockTokenCheckoutHandler.SubmitCheckoutEvidenceAsync(
            TokenCheckout.Id,
            _evidenceForm.ListEvidence);

        result.Match(
            onSuccess: async _ =>
            {
                ResetEvidenceForm();

                await OnSubmitted.InvokeAsync();
            },
            onError: error =>
            {

            });

        await CloseSubmitEvidenceModalAsync();
    }
}