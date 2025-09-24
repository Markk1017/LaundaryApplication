using System;
using System.ComponentModel.DataAnnotations;

namespace LaundryserviceAPI.Models
{
    public class Services
    {
        public int? servicecategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? ServiceDescription { get; set; }

        public int? SubCategoryId { get; set; }
        public string? SubCategoryName { get; set; }
    }
}
