using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LaundryService.Models.LoginRegister
{
    public class UserDetails
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [RegularExpression(@"^[A-Za-z\s]{2,50}$", ErrorMessage = "Full Name should contain only letters and spaces (2-50 characters)")]
          public string FullName { get; set; }
        [Required(ErrorMessage = "Age is required")]
        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100")] 
        public int Age { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }


        public int GenderId { get; set; }

        public string? GenderName { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        [DataType(DataType.Password)] 
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit Indian phone number starting with 6-9")]
        public string Phone { get; set; }

        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit Alternate Phone number starting with 6-9")]
        public string? AlternatePhone { get; set; }

        
        public string? ProfileImage { get; set; }

            public int GroupId { get; set; }
       // public Group Group { get; set; }

     //   public UserAddress Addresses { get; set; }
    }


    
}
