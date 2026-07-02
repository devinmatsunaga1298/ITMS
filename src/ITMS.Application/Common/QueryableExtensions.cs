// ITMS.Application/Common/QueryableExtensions.cs
using Microsoft.EntityFrameworkCore;

namespace ITMS.Application.Common;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, PageRequest req, CancellationToken ct = default)
    {
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((req.Page - 1) * req.PageSize)
            .Take(req.PageSize)
            .ToListAsync(ct);
        return new PagedResult<T>(items, total, req.Page, req.PageSize);
    }
}