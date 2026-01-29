using Microsoft.AspNetCore.Http.Features;

namespace UserManagement.Application.Common.Pagination
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; }
        public int TotalCount { get; }
        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasNext => PageIndex < TotalPages;
        public bool HasPrevious => PageIndex > 1;
        public PagedResult(
        IReadOnlyList<T> items,
        int totalCount,
        PaginationParams pagination)
        {
            Items = items;
            TotalCount = totalCount;
            PageIndex = pagination.PageIndex;
            PageSize = pagination.PageSize;
        }
    }
}
