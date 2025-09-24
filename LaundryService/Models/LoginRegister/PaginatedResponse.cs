using LaundryService.Models.Cart;
using LaundryService.Models.Products;

namespace LaundryService.Models.LoginRegister
{
    public class PaginatedResponse
    {
        public List<Registeruserview> Users { get; set; }

        public List<ProductsDetails> Products { get; set; }
        public List<OrderSummaryModel>  ordersummary { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int Totalcount { get; set; }
    }
}
