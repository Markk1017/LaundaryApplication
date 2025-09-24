using LaundryserviceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace LaundryserviceAPI.Controllers
{
    [ApiController]
    
    [Route("api/[controller]")]
    public class Register : Controller
    {
        
        private string connectionstring = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";


        [HttpPost]
        [Route("RegisterUser")]
        public IActionResult RegisterUser(Registeruserview objUserDetails)
        {
            using (SqlConnection objsqlconnection = new SqlConnection(connectionstring))
            {
                objsqlconnection.Open();
                SqlCommand objsqlcommand = new SqlCommand("InsertUserWithAddress", objsqlconnection);
                objsqlcommand.CommandType = CommandType.StoredProcedure;

                objsqlcommand.CommandText = "InsertUserWithAddress";

                objsqlcommand.Parameters.AddWithValue("@FullName", objUserDetails.UserdetailsModel.FullName);
                objsqlcommand.Parameters.AddWithValue("@Age", objUserDetails.UserdetailsModel.Age);
                objsqlcommand.Parameters.AddWithValue("@Email", objUserDetails.UserdetailsModel.Email);
                objsqlcommand.Parameters.AddWithValue("@Password", objUserDetails.UserdetailsModel.Password);
                objsqlcommand.Parameters.AddWithValue("@Phone", objUserDetails.UserdetailsModel.Phone);
                objsqlcommand.Parameters.AddWithValue("@AlternatePhone", objUserDetails.UserdetailsModel.AlternatePhone ?? "");
                objsqlcommand.Parameters.AddWithValue("@ProfileImage", objUserDetails.UserdetailsModel.ProfileImage ?? "");
                objsqlcommand.Parameters.AddWithValue("GenderId", objUserDetails.UserdetailsModel.GenderId);
                // Address parameters
                objsqlcommand.Parameters.AddWithValue("@AddressLine1", objUserDetails.Address.AddressLine1);
                objsqlcommand.Parameters.AddWithValue("@AddressLine2", objUserDetails.Address.AddressLine2 ?? "");
                objsqlcommand.Parameters.AddWithValue("@City", objUserDetails.Address.City);
                objsqlcommand.Parameters.AddWithValue("@State", objUserDetails.Address.State);
                objsqlcommand.Parameters.AddWithValue("@PostalCode", objUserDetails.Address.PostalCode);
                objsqlcommand.Parameters.AddWithValue("@Country", objUserDetails.Address.Country ?? "India");
                objsqlcommand.Parameters.AddWithValue("@AddressType", objUserDetails.Address.AddressType ?? "Home");
                objsqlcommand.Parameters.AddWithValue("@IsPrimary", objUserDetails.Address.IsPrimary);


                objsqlcommand.Connection = objsqlconnection;

                objsqlcommand.ExecuteNonQuery();
                objsqlconnection.Close();
                return Ok("User Registered Successfully");
            }
        }

    }
}
