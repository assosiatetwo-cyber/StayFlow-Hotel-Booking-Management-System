namespace StayFlow.Application.Hotels;

public enum HotelSortBy
{
    Name,
    Location
}

public sealed record HotelSearchCriteria(
    string? Search,
    string? Location,
    int Page,
    int PageSize,
    HotelSortBy SortBy,
    bool Descending);
