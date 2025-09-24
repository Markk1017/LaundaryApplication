using System;
using System.ComponentModel.DataAnnotations;

namespace LaundryserviceAPI.Models
{
    public class ProductsDetails
    {
        public int? ItemId { get; set; }

        public int? SubCategoryId { get; set; }

        [Required(ErrorMessage = "Item Name is required")]
        [RegularExpression(@"^[A-Za-z\s]{2,50}$", ErrorMessage = "Item Name should contain only letters and spaces (2-50 characters)")]
        public string? ItemName { get; set; }

        public Decimal? Price { get; set; }

        public string? IconPath { get; set; }

        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public Decimal? TotalTaxRate { get; set; }
        public Decimal? TotalTaxAmount { get; set; }

        public Decimal? TotalPrice { get; set; }

        public List<QuantityAttribute> AvailableQuantities { get; set; } = new List<QuantityAttribute>();
    }
}
