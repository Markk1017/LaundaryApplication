namespace LaundryService.Models.Products
{
    public class ProductsPaginationRequest
    {
        public string SortBy { get; set; }
        public bool IsAsc { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
