using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetSmartLockTokenCheckoutsByEmail;

public record GetSmartLockTokenCheckoutsByEmailResponse(
    IReadOnlyList<SiteSmartLockTokenCheckoutPreviewDto> Checkouts);