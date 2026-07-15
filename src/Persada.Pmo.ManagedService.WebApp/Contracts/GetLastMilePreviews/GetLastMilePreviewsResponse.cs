using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetLastMilePreviews;

public record GetLastMilePreviewsResponse(IReadOnlyList<LastMilePreviewDto> LastMilePreviews);