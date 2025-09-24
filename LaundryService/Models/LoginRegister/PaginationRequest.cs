namespace LaundryService.Models.LoginRegister
{
    public class PaginationRequest
    {
        public string SortBy { get; set; }
        public bool IsAsc { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
