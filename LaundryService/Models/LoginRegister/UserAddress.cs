namespace LaundryService.Models.LoginRegister
{
    public class UserAddress
    {
       
            public int AddressId { get; set; }
            public int UserId { get; set; }
            public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; } = "";
            public string City { get; set; }
            public string State { get; set; }
            public int PostalCode { get; set; }
            public string? Country { get; set; } = "India";
            public string? AddressType { get; set; }
            public bool IsPrimary { get; set; }

        public string FullName { get; set; }
    }
}
