namespace WebApp.DTOs
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = [];
        public PagingMetadata Metadata { get; set; } = new PagingMetadata();
    }

    public class PagingMetadata
    {
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public bool HasNext { get; set; }
        public bool HasPrevious { get; set; }
    }
}
