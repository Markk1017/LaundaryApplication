using System;
using System.ComponentModel.DataAnnotations;

namespace LaundryserviceAPI.Models
{
    public class ProductsPaginatedResponse
    {
      

        public List<ProductsDetails> Products { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int Totalcount { get; set; }
    }
}
