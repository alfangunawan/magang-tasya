using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetSiteList;

public record GetSiteListResponse(IReadOnlyList<SiteSnippetDto> Sites);