namespace ForumFlow.Application.Common.Models;

public record PaginationMeta(int Page, int PageSize, int TotalItems)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalItems / PageSize);
}

public record PagedResult<T>(IReadOnlyList<T> Items, PaginationMeta Meta)
{
    public static PagedResult<T> Create(
        IReadOnlyList<T> items,
        int page,
        int pageSize,
        int totalItems
    ) => new(items, new PaginationMeta(page, pageSize, totalItems));
}
