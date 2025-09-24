namespace LaundryService.Models.LoginRegister
{
    public class SearchOrderCriteria
    {
        public int? OrderId { get; set; }
        public string? CustomerName { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? Status { get; set; }
    }
}
