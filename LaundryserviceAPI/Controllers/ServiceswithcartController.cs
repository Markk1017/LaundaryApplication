using LaundryserviceAPI.Models;
using LaundryserviceAPI.Models.Cart;
using LaundryServiceAPI.Models.Cart;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LaundryserviceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceswithcartController : Controller
    {
        private string connectionString = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";


        [HttpPost]
        [Route("addtocart")]
        public IActionResult AddToCart([FromBody] CartRequestModel model)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddOrUpdateCartItem", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", model.UserId);
                cmd.Parameters.AddWithValue("@ProductId", model.ProductId);
               // cmd.Parameters.AddWithValue("@QuantityId", model.QuantityId);
                cmd.Parameters.AddWithValue("Quantity", model.Quantity);
                cmd.Parameters.AddWithValue("isAdminOrder", model.isAdminOrder);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return Ok("Item added/updated in cart.");
            }
        }
        [HttpGet]
        [Route("GetCartItemsByUserId/{userId}")]
       
        public IActionResult GetCartItemsByUserId(int userId)
        {
            List<CartItemModel> items = new List<CartItemModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetCartItemsByUserId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new CartItemModel
                        {
                            CartDetailId = (int)reader["CartDetailId"],
                            CartMasterId = (int)reader["CartMasterId"],
                            ProductId = (int)reader["ProductId"],
                            ItemName = reader["ItemName"].ToString(),
                            CategoryName = reader["CategoryName"].ToString(),

                            Quantity = (int)reader["Quantity"],
                           
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            BasePrice = reader["BasePrice"] != DBNull.Value ? Convert.ToDecimal(reader["BasePrice"]) : 0,

                            BaseTotal = reader["BaseTotal"] != DBNull.Value ? Convert.ToDecimal(reader["BaseTotal"]) : 0,
                            TaxTotal = reader["TaxTotal"] != DBNull.Value ? Convert.ToDecimal(reader["TaxTotal"]) : 0,
                           
                            GrandTotal = reader["GrandTotal"] != DBNull.Value ? Convert.ToDecimal(reader["GrandTotal"]) : 0,
                             cartcount = reader["TotalCount"] != DBNull.Value ? Convert.ToInt32(reader["TotalCount"]) : 0
                        });
                    }

                }
                con.Close();
            }

            return Ok(items);
        }

        [HttpDelete]
        [Route("removecartitem/{cartDetailId}")]
        public IActionResult RemoveCartItem(int cartDetailId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("RemoveCartItem", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CartDetailId", cartDetailId);

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                con.Close();

                if (rows > 0)
                    return Ok(new { success = true });
                else
                    return NotFound(new { success = false, message = "Item not found" });
            }
        }


        [HttpPost]
        [Route("placeorderfromcart")]
        public IActionResult PlaceOrderFromCart([FromBody] OrderRequestModel model)
        {
            OrderSummaryModel objorderSummaryModel = new OrderSummaryModel();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("PlaceOrderFromCart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", model.UserId);
                cmd.Parameters.AddWithValue("@PickUpDate", model.PickUpDate);
                cmd.Parameters.AddWithValue("@DeliveryDate", model.DeliveryDate);
                cmd.Parameters.AddWithValue("@Notes", model.Notes ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Orderedby", model.Orderedby);

                con.Open();
                var orderId = cmd.ExecuteScalar();
                objorderSummaryModel.OrderId = (int)orderId;
                return Ok(objorderSummaryModel.OrderId);
            }
        }
        
        [HttpPost]
        [Route("adduseraadress")]
        public async Task<IActionResult> AddUserAddress(CheckoutViewModel user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Adduseraddressduringcheckout", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", user.adduseraddress.UserId);

                cmd.Parameters.AddWithValue("@AddressLine1", user.adduseraddress.AddressLine1);
                cmd.Parameters.AddWithValue("@AddressLine2", user.adduseraddress.AddressLine2 ?? "");
                cmd.Parameters.AddWithValue("@City", user.adduseraddress.City);
                cmd.Parameters.AddWithValue("@State", user.adduseraddress.State);
                cmd.Parameters.AddWithValue("@PostalCode", user.adduseraddress.PostalCode);
                cmd.Parameters.AddWithValue("@Country", user.adduseraddress.Country ?? "India");
                cmd.Parameters.AddWithValue("@AddressType", user.adduseraddress.AddressType ?? "Home");
                cmd.Parameters.AddWithValue("@IsPrimary", user.adduseraddress.IsPrimary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }
        [HttpGet]
        [Route("GetOrderSummaryById/{orderId}")]
        public IActionResult GetOrderSummaryById(int orderId)
        {
            OrderSummaryModel summary = new OrderSummaryModel();
            summary.Items = new List<OrderItemModel>();
            summary.address = new UserAddress();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetOrderSummaryByOrderId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        summary.OrderId = orderId;
                        summary.OrderDate = Convert.ToDateTime(reader["OrderDate"]);
                        summary.FullName = reader["FullName"].ToString();
                        summary.BasePriceTotal = Convert.ToDecimal(reader["BasePriceTotal"]);
                        summary.TaxTotal = Convert.ToDecimal(reader["TaxTotal"]);
                        summary.ConvenienceFee = Convert.ToDecimal(reader["ConvenienceFee"]);
                        summary.GrandTotal = Convert.ToDecimal(reader["GrandTotal"]);
                        summary.PickUpDate = Convert.ToDateTime(reader["PickUpDate"]);
                        summary.DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]);
                        summary.Status = reader["Status"].ToString();
                        summary.AssignedEmployee = reader["AssignedEmployee"] == DBNull.Value ? "Not Yet Assigned": reader["AssignedEmployee"].ToString();
                    }


                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            summary.Items.Add(new OrderItemModel
                            {
                                ItemName = reader["ItemName"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                PricePerUnit = Convert.ToDecimal(reader["BasePrice"]),
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"])
                            });
                        }
                    }
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            summary.address = new UserAddress
                            {
                                AddressLine1 = reader["AddressLine1"].ToString(),
                                AddressLine2 = reader["AddressLine2"].ToString(),
                                City = reader["City"].ToString(),
                                State = reader["State"].ToString(),
                                PostalCode = Convert.ToInt32(reader["PostalCode"])

                            };
                        }
                    }
                }
            }  
            return Ok(summary);
        }

    }

}
