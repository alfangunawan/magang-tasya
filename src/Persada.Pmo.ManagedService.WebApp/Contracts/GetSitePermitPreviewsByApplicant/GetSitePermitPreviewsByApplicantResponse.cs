using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitPreviewsByApplicant;

public record GetSitePermitPreviewsByApplicantResponse(
    IReadOnlyList<SitePermitPreviewDto> PermitPreviews);