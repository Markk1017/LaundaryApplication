
namespace LaundryserviceAPI.Models.Cart
{
    public class CartItemModel
    {
        public int cartcount { get; set; }
        public int CartId { get; set; }
        public int CartDetailId { get; set; }
        public int CartMasterId { get; set; }
        public int ProductId { get; set; }
        public string ItemName { get; set; }
        public string SubCategoryName { get; set; }

        public string CategoryName { get; set; }
        public string QuantityLabel { get; set; }
        public int Quantity { get; set; }
        public decimal BasePrice { get; set; }
        public decimal BaseTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal ConvenienceFee { get; set; }
        public decimal GrandTotal { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
