namespace LaundryserviceAPI.Models
{
    public class Registeruserview
    {
        public UserDetails UserdetailsModel { get; set; } = new UserDetails();
        public UserAddress Address { get; set; } = new UserAddress();
        public List<Gender> Gender { get; set; }

    }
}
