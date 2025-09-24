namespace LaundryService.Models.LoginRegister
{
    public class Searchcriteria
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public int? GroupId { get; set; } = null;
    }
}
