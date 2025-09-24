using LaundryService.Models.Products;

namespace LaundryService.Models.Products
{
    public class ProductsPaginatedResponse
    {
      

        public List<ProductsDetails> Products { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int Totalcount { get; set; }
    }
}
