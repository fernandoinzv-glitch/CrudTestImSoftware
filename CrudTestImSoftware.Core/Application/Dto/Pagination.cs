namespace CrudTestImSoftware.Core.Application.Dto
{ 

    /// <summary>
    /// Class Pagination.
    /// </summary>
    public class Pagination
    {
        public string SortOrder { get; set; } = "ASC";
        public string SortColumn { get; set; } = "Id";
        public int PageNumber { get; set; } = 1;
        public int PageRecords { get; set; } = 10;
    }
}
