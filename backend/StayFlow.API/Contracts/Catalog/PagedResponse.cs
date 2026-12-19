namespace StayFlow.API.Contracts.Catalog;

/// <summary>A page of results with its pagination metadata.</summary>
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
