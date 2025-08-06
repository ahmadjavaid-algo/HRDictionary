namespace HRDictionaryAPI.DTOs
{
    public class PagedTechStackRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
