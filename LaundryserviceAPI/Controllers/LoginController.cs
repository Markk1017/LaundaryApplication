using LaundryserviceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace LaundryserviceAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : Controller
    {
        
        private string connectionstring = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";


        [HttpPost]
        [Route("Login")]
        public IActionResult Login(Loginuser objLoginuser)
        {
            using (SqlConnection objsqlconnection = new SqlConnection(connectionstring))
            {
                using (SqlCommand objsqlcommand = new SqlCommand("LoginUser", objsqlconnection))
                {
                    objsqlcommand.CommandType = CommandType.StoredProcedure;
                    objsqlcommand.Parameters.AddWithValue("@Email", objLoginuser.Email);
                    objsqlcommand.Parameters.AddWithValue("@Password", objLoginuser.Password);

                    objsqlconnection.Open();
                    using (SqlDataReader reader = objsqlcommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new
                            {
                                UserId = reader["UserId"],
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                GroupId = reader["GroupId"]
                            };

                            objsqlconnection.Close();
                           

                            return Ok(user);
                            
                        }
                        else
                        {
                            objsqlconnection.Close();
                            return Ok("Invalid credentials");
                            //return the error properly and change

                        }


                    }
                }
            }
        }
        public class GroupRequest
        {
            public int GroupId { get; set; }
        }
        [HttpPost]
        [Route("GetRolesByGroupId")]
        public IActionResult GetRolesByGroupId([FromBody] GroupRequest request)
        {
            var roles = new List<string>();
            using (SqlConnection objsqlconnection = new SqlConnection(connectionstring))
            {
                using (SqlCommand objsqlcommand = new SqlCommand("Authorizeuser", objsqlconnection))
                {
                    
                    objsqlcommand.CommandType = CommandType.StoredProcedure;
                    objsqlcommand.Parameters.AddWithValue("@GroupId", request.GroupId);


                    objsqlconnection.Open();
                    SqlDataReader reader = objsqlcommand.ExecuteReader();


                    while (reader.Read())
                    {
                        roles.Add(reader["RoleName"].ToString());
                    }
                }
            }

            return Ok(roles);
        }
    }
}
