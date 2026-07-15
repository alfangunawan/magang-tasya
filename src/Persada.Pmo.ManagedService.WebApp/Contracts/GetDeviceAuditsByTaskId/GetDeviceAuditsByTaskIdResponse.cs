using Persada.Pmo.ManagedService.Core.Models.Dtos;

namespace Persada.Pmo.ManagedService.WebApp.Contracts.GetDeviceAuditsByTaskId;

public record GetDeviceAuditsByTaskIdResponse(IReadOnlyList<DeviceAuditDetailDto> DeviceAudits);