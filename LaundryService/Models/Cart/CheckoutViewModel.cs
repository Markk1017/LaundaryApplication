using Laundryservice.Models.Cart;
using LaundryService.Models.LoginRegister;

namespace LaundryService.Models.Cart
{
    public class CheckoutViewModel
    {
        public string UserName { get; set; }
        public int UserId { get; set; }

        public List<UserAddress> UserAddresses { get; set; }

        public UserAddress adduseraddress { get; set; }
        public int? SelectedAddressId { get; set; }

        public DateTime? PickupDate { get; set; }
        public DateTime? DeliveryDate { get; set; }

        public string Notes { get; set; }
        public List<CartItemModel> CartItems { get; set; }

        public decimal BasePriceTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal ConvenienceFee { get; set; }
        public decimal GrandTotal => BasePriceTotal + TaxTotal + ConvenienceFee;

        public int? Orderedby { get; set; }
    }
}
