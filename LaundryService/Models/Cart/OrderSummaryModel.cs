using LaundryService.Models.LoginRegister;

namespace LaundryService.Models.Cart
{
    public class OrderSummaryModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string FullName { get; set; }
        public List<OrderItemModel> Items { get; set; }
        public decimal BasePriceTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal ConvenienceFee { get; set; }
        public decimal GrandTotal { get; set; }
        public string Status { get; set; }

        public DateTime PickUpDate { get; set; }
        public DateTime DeliveryDate { get; set; }

        public UserAddress address { get; set; }

        public string AssignedEmployee { get; set; }

        public string Orderedby { get; set; }
    }
}
