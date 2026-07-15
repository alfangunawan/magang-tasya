namespace Persada.Pmo.ManagedService.Core.Models.Filters;

public record DateRangeFilter(
    DateTime? FromDate,
    DateTime? ToDate);