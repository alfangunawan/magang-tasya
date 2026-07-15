namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record SmartLockTokenCheckoutFilter(
    string? CheckoutNumber,
    string? ApplicantName,
    string? ApplicantEmail,
    string? PermitNumber,
    string[] RequestStatus,
    string? Evidence);