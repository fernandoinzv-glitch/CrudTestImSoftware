namespace CrudTestImSoftware.Core.Application.Dto
{

    public class PaginatedListInfo<T>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public int PageCount { get; set; }
        public int TotalCount { get; set; }
        public List<T> Values { get; set; } = [];
    }
}