// ITMS.Application/Common/PagedResult.cs
namespace ITMS.Application.Common;

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class PageRequest
{
    private const int MaxPageSize = 200;
    public int Page { get; init; } = 1;
    private int _pageSize = 25;
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value is < 1 or > MaxPageSize ? 25 : value;
    }
    public string? SortBy { get; init; }
    public string? SortDir { get; init; } = "asc";
}