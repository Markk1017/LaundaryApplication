namespace LaundryserviceAPI.Models.Cart
{
    public class OrderRequestModel
    {
        public int UserId { get; set; }
        public DateTime PickUpDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string? Notes { get; set; }
        public int Orderedby { get; set; }
    }
}
