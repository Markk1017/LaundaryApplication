using LaundryserviceAPI.Hubs;
using LaundryserviceAPI.Models;
using LaundryserviceAPI.Models.Cart;
using LaundryServiceAPI.Models.Cart;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;




namespace LaundryserviceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminScreenController : Controller
    {

        private readonly IHubContext<NotificationHub> _hub;

        public AdminScreenController(IHubContext<NotificationHub> hub)
        {
            _hub = hub;
        }
        private string connectionString = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";

        [HttpPost]
        [Route("getallordersadminside")]
        public IActionResult GetAllOrdersAdminSide(PaginationRequest request)
        {
            List<OrderSummaryModel> orders = new();
            int totalCount = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new("GetAllOrdersAdminSidePagination", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Page", request.Page);
                cmd.Parameters.AddWithValue("@PageSize", request.PageSize);
                cmd.Parameters.AddWithValue("@SortBy", request.SortBy ?? "OrderId");
                cmd.Parameters.AddWithValue("@SortDirection", request.IsAsc ? "ASC" : "DESC");
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new OrderSummaryModel
                        {
                            OrderId = (int)reader["OrderId"],
                            FullName = reader["CustomerName"].ToString(),
                            OrderDate = (DateTime)reader["OrderDate"],
                            Status = reader["Status"].ToString(),
                            AssignedEmployee = reader["AssignedEmployee"]?.ToString(),
                            Orderedby = reader["Orderedby"].ToString()
                        }); 
                    }
                    if (reader.NextResult() && reader.Read())
                    {
                        totalCount = Convert.ToInt32(reader["TotalCount"]);
                    }
                    con.Close();
                }
            }
            var response = new PaginatedResponse
            {
                ordersummary = orders,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                CurrentPage = request.Page,
                Totalcount = totalCount
            };

            return Ok(response);
           
        }
        [HttpPost]
        [Route("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus(OrderStatusModel model)
        {
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UpdateOrderStatus", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderId", model.OrderId);
                cmd.Parameters.AddWithValue("@Status", model.OrderStatus);
                con.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            if (rowsAffected > 0)
            {
                await _hub.Clients.All.SendAsync("ReceiveNotification", $"Order {model.OrderId} status updated to {model.OrderStatus}");

                return Ok();
            }
            else
            {
                return BadRequest("Update failed");
            } 
        }
        [HttpPost]
        [Route("searchorders")]
        public IActionResult SearchOrders(SearchOrderCriteria objsearchorderinput)
        {
            List<OrderSummaryModel> objOrderSummaryModel = new List<OrderSummaryModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SearchOrders", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OrderId", objsearchorderinput.OrderId.HasValue ? (object)objsearchorderinput.OrderId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomerName", string.IsNullOrEmpty(objsearchorderinput.CustomerName) ? (object)DBNull.Value : objsearchorderinput.CustomerName);
                cmd.Parameters.AddWithValue("@OrderDate", objsearchorderinput.OrderDate.HasValue ? (object)objsearchorderinput.OrderDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(objsearchorderinput.Status) ? (object)DBNull.Value : objsearchorderinput.Status);


                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    objOrderSummaryModel.Add( new OrderSummaryModel
                    {
                        OrderId = Convert.ToInt32(reader["OrderId"]),
                        FullName = reader["FullName"].ToString(),
                        OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                        Status = reader["Status"].ToString(),
                        AssignedEmployee = reader["AssignedEmployee"].ToString(),
                        Orderedby = reader["Orderedby"].ToString()
                    }); 
                }
                con.Close();
            }
              return Ok(objOrderSummaryModel);
        }
    }

    // testing main branch
    
}
