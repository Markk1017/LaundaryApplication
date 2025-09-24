using Microsoft.AspNetCore.Mvc.Rendering;

namespace LaundryService.Models.LoginRegister
{
    public class Registeruserview
    {
       
            public UserDetails UserdetailsModel { get; set; } = new UserDetails();
            public UserAddress Address { get; set; } = new UserAddress();

        public List<Gender> Gender { get; set; }

    }
}
