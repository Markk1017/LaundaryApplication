namespace LaundryService.CustomAttributes
{
    public class enumsexample
    {
       public enum rolenames
        {
            // get roles id and assign value to enum in class and use that in customattribute where ever needed
            AccessAdminDashboard 
         }

        public enum Groupid
        {
            Admin = 1,
            Manager = 2,
            Employees = 3,
            Customers = 4
        }
    }
}
