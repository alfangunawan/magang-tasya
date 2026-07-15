using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetKeyCheckoutByFmId;

public record GetKeyCheckoutByFmIdResponse(IReadOnlyList<SiteKeyCheckoutDetailDto> KeyCheckouts);