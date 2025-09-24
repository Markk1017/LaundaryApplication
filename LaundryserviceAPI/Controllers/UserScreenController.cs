using LaundryserviceAPI.Models;
using LaundryServiceAPI.Models.Cart;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using System.Data;
using System.Data.SqlClient;
using static LaundryserviceAPI.Controllers.LoginController;



namespace LaundryserviceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class UserScreenController : Controller
    {
        private string connectionString = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";


        [HttpGet]
        [Route("getuserbyid/{userId}")]
        public IActionResult GetUserById(int userId)
        {
            UserDetails userView = new UserDetails();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetUserByIdAdmin", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        userView. UserId = Convert.ToInt32(reader["UserId"]);
                        userView.FullName = reader["FullName"].ToString();
                        userView.Age = Convert.ToInt32(reader["Age"]);
                        userView.Email = reader["Email"].ToString();
                        userView.Password = reader["Password"].ToString();
                        userView.Phone = reader["Phone"].ToString();
                        userView.AlternatePhone = reader["AlternatePhone"]?.ToString();
                        userView.ProfileImage = reader["ProfileImage"]?.ToString();
                         
                    }
                }
            }

            return Ok(userView);
        }
        [HttpGet]
        [Route("getuseraddressbyid/{userId}")]
        public IActionResult GetUserAddressById(int userId)
        {
            List<UserAddress> objUserAddress = new List<UserAddress>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetUserByIdAdmin", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var address = new UserAddress
                        {
                            AddressId = Convert.ToInt32(reader["AddressId"]),
                            AddressLine1 = reader["AddressLine1"].ToString(),
                            AddressLine2 = reader["AddressLine2"]?.ToString(),
                            City = reader["City"].ToString(),
                            State = reader["State"].ToString(),
                            PostalCode = Convert.ToInt32(reader["PostalCode"]),
                            Country = reader["Country"]?.ToString(),
                            AddressType = reader["AddressType"]?.ToString(),
                            IsPrimary = Convert.ToBoolean(reader["IsPrimary"]),
                            FullName = reader["FullName"].ToString()
                        };

                        objUserAddress.Add(address);
                    }
                }  
            }

            return Ok(objUserAddress);
        }
        [HttpPost]
        [Route("edituserprofile")]
        public IActionResult EditUserprofile(UserDetails user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UpdateUserprofile", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                cmd.Parameters.AddWithValue("@Age", user.Age);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Phone", user.Phone);
                cmd.Parameters.AddWithValue("@AlternatePhone", user.AlternatePhone ?? "");
                cmd.Parameters.AddWithValue("@ProfileImage", user.ProfileImage ?? "");
              

               
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }
        [HttpPost]
        [Route("edituseraddress")]
        public IActionResult EditUserAddress(UserAddress user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("AddOrUpdateUserAddressuserside", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("AddressId", user.AddressId);
                cmd.Parameters.AddWithValue("UserId", user.UserId);
                cmd.Parameters.AddWithValue("@AddressLine1", user.AddressLine1);
                cmd.Parameters.AddWithValue("@AddressLine2", user.AddressLine2 ?? "");
                cmd.Parameters.AddWithValue("@City", user.City);
                cmd.Parameters.AddWithValue("@State", user.State);
                cmd.Parameters.AddWithValue("@PostalCode", user.PostalCode);
                cmd.Parameters.AddWithValue("@Country", user.Country ?? "India");
                cmd.Parameters.AddWithValue("@AddressType", user.AddressType ?? "Home");
                cmd.Parameters.AddWithValue("@IsPrimary", user.IsPrimary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }
        [HttpGet]
        [Route("getordersbyuser/{userId}")]
        public IActionResult GetOrdersByUserId(int userId)
        {
            List<OrderSummaryModel> orders = new List<OrderSummaryModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetOrdersByUserId", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var orderId = Convert.ToInt32(reader["OrderId"]);
                            var existing = orders.FirstOrDefault(o => o.OrderId == orderId);

                            if (existing == null)
                            {
                                existing = new OrderSummaryModel
                                {
                                    OrderId = orderId,
                                    OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                    FullName = reader["FullName"].ToString(),
                                    PickUpDate = Convert.ToDateTime(reader["PickUpDate"]),
                                    DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]),
                                    Status = reader["Status"].ToString(),
                                    BasePriceTotal = Convert.ToDecimal(reader["BasePriceTotal"]),
                                    TaxTotal = Convert.ToDecimal(reader["TaxTotal"]),
                                    ConvenienceFee = Convert.ToDecimal(reader["ConvenienceFee"]),
                                    GrandTotal = Convert.ToDecimal(reader["GrandTotal"]),
                                    Items = new List<OrderItemModel>()
                                };

                                orders.Add(existing);
                            }

                            existing.Items.Add(new OrderItemModel
                            {
                                ItemName = reader["ItemName"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                PricePerUnit = Convert.ToDecimal(reader["BasePrice"]),
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),

                            });
                        }
                    }
                    con.Close();
                }
            }

            return Ok(orders);
        }
    }
}
