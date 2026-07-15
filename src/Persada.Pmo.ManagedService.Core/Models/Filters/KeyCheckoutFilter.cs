namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record KeyCheckoutFilter(
    string? CheckoutNumber,
    string? ApplicantName,
    string? ApplicantEmail,
    string? PermitNumber,
    string[] RequestStatus);