namespace LaundryService.Models.Products
{
    public class SubCategory
    {
        public int SubCategoryId { get; set; }
        
        public string SubCategoryName { get; set; }
        public int ServiceCategoryId { get; set; }
        public string? CategoryName { get; set; }



    }
}
