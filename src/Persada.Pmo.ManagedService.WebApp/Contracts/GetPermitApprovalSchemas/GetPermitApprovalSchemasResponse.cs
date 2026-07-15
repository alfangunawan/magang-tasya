using Persada.Pmo.ManagedService.Core.Models.Entities;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetSitePermitApprovalSchemas;

public record GetPermitApprovalSchemasResponse(
    IReadOnlyList<SitePermitApprovalSchema> SitePermitApprovalSchemas);