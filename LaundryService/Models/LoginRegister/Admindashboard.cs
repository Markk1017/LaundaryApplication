namespace LaundryService.Models.LoginRegister
{
    public class Admindashboard
    {
        public List<Registeruserview> UserDetails { get; set; }
        public Products.ProductsDetails products { get; set; }
        public List<Groups> Groups { get; set; }
        public List<Gender> Gender { get; set; }
    }
}
