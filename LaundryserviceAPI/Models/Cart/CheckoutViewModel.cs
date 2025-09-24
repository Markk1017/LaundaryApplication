using LaundryserviceAPI.Models.Cart;
using System;
using System.ComponentModel.DataAnnotations;

namespace LaundryserviceAPI.Models
{
    public class CheckoutViewModel
    {
        public string UserName { get; set; }
        public int UserId { get; set; }

        public List<UserAddress> UserAddresses { get; set; }

        public UserAddress adduseraddress { get; set; }
        public int? SelectedAddressId { get; set; }

        public DateOnly? PickupDate { get; set; }
        public DateOnly? DeliveryDate { get; set; }
        public string Notes { get; set; }
        public List<CartItemModel> CartItems { get; set; }

        public decimal BasePriceTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal ConvenienceFee { get; set; }
        public decimal GrandTotal => BasePriceTotal + TaxTotal + ConvenienceFee;

        public int? Orderedby { get; set; }
    }
}
