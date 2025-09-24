namespace LaundryserviceAPI.Models
{
    public class Admindashboard
    {
      
            public List<Registeruserview> UserDetails { get; set; }
        public ProductsDetails products { get; set; }
        public List<Groups> Groups { get; set; }
        public List<Gender> Gender { get; set; }

    }
}
