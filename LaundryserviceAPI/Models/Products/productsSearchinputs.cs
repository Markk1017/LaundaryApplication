using System;
using System.ComponentModel.DataAnnotations;

namespace LaundryserviceAPI.Models
{
    public class productsSearchinputs
    {
        public string? ItemName { get; set; }
        public int? ServiceCategoryId { get; set; } = null;
        public int? SubCategoryId { get; set; } = null ;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
