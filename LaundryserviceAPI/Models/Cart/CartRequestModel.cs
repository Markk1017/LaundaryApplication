namespace LaundryserviceAPI.Models.Cart
{
    public class CartRequestModel
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
      //  public int QuantityId { get; set; }
        public int Quantity { get; set; }
        public int? isAdminOrder { get; set; }
        public string? FullName { get; set; }
    }
}
