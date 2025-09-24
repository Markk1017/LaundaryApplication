using System;
using System.ComponentModel.DataAnnotations;

namespace LaundryserviceAPI.Models
{
    public class QuantityAttribute
    {
        public int QuantityId { get; set; }
        public string QuantityLabel { get; set; }
        public decimal QuantityValue { get; set; }
    }
}
