using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace UserManagement.Application.Common.Pagination
{
    public class PaginationParams
    {
        private const int MaxPageSize = 50;
        public int PageIndex { get; set; } = 1;
        private int _pageSize = 10;
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; } = false;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }
}
