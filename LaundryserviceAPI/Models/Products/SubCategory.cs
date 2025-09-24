namespace LaundryserviceAPI.Models.Products
{
    public class SubCategory
    {
        public int? SubCategoryId { get; set; }

        public string? SubCategoryName { get; set; }
        public int? serviceCategoryId { get; set; }
        public string? CategoryName { get; set; }

    }
}
