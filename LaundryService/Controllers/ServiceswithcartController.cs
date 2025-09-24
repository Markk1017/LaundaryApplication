using Laundryservice.Models.Cart;
using LaundryService.Models.Cart;
using LaundryService.Models.LoginRegister;
using LaundryService.Models.Products;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace LaundryService.Controllers
{
    public class ServiceswithcartController : Controller
    {
        public async Task<IActionResult> OpenServiceCatalog( int? UserId)
        {
            int actualUserId;

            if (UserId.HasValue)
            {
                actualUserId = UserId.Value; // Admin placing order
                                            
                var sessionUserId = HttpContext.Session.GetInt32("UserId");
                ViewBag.IsAdminOrder = sessionUserId;
               
            }
            else
            {
                // Logged-in user placing their own order
                var sessionUserId = HttpContext.Session.GetInt32("UserId");
                //if (sessionUserId == null)
                //    return RedirectToAction("Login", "Account");

                actualUserId = sessionUserId ?? 0;
                ViewBag.IsAdminOrder = 0;
               
            }

            ViewBag.OrderForUserId = actualUserId;

            ProductManagement objproductManagement = new ProductManagement();
                var serviceItems = await objproductManagement.GetAllProductswithQuantityForAddtoCart();
           
            var dashboardList = serviceItems.Select(p => new Admindashboard
            {
              
                products = p

            }).ToList();

           
            return View("~/Views/Services/PriceListwithaddtocart.cshtml", dashboardList);
        }

        public JsonResult AddToCart(int userId, int productId, int quantity, int isadminorder )
        {
            var client = new HttpClient();
            var data = new
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity,
                isAdminOrder = isadminorder
                
            };

            client.BaseAddress = new Uri("https://localhost:7111");

            var postTask = client.PostAsJsonAsync("api/Serviceswithcart/addtocart", data);
            postTask.Wait();

            var response = postTask.Result;
           
                return Json(response.IsSuccessStatusCode);
            
        }
        public async Task<IActionResult> GetCartView(int userId)
        {
            var client = new HttpClient();

            client.BaseAddress = new Uri("https://localhost:7111");

            var response = await client.GetAsync($"api/Serviceswithcart/GetCartItemsByUserId/{userId}");

            decimal convenienceFee = 50; 
            ViewBag.ConvenienceFee = convenienceFee;
            
            var data = await response.Content.ReadFromJsonAsync<List<CartItemModel>>();

            ViewBag.cartcount = data.Count();
            return PartialView("~/Views/Services/cartpopup.cshtml", data);
        }
       
        public JsonResult RemoveFromCart(int cartDetailId)
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7111");

            var response = client.DeleteAsync($"api/Serviceswithcart/removecartitem/{cartDetailId}").Result;

            return Json(response.IsSuccessStatusCode);
        }

        
        public IActionResult PlaceOrder(OrderRequestModel model)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = client.PostAsJsonAsync("api/Serviceswithcart/placeorderfromcart", model).Result;

                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadFromJsonAsync<int>().Result;
                    int orderId = result;
                    TempData["Success"] = "Order placed successfully!";
                    return RedirectToAction("OrderSummary", new { orderId = orderId });
                }

                else
                {
                    var errorText =  response.Content.ReadAsStringAsync();
                    TempData["Error"] = "Failed to place order. Please try again.";
                    return RedirectToAction("Checkout");
                }
            }
        }
      
        public async Task<IActionResult> Checkout(int? userId)
        {
            int actualUserId;
            if (userId.HasValue)
            {
                actualUserId = userId.Value; // Admin placing order
 
            }
            else
            {
                actualUserId = HttpContext.Session.GetInt32("UserId") ?? 0;
             }
            int? orderedBy = HttpContext.Session.GetInt32("UserId");

            // int userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));
            // string userName = HttpContext.Session.GetString("UserName");


            List<UserAddress> userAddresses = new();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/UserScreen/getuseraddressbyid/{actualUserId}");
                if (response.IsSuccessStatusCode)
                {
                    userAddresses = await response.Content.ReadFromJsonAsync<List<UserAddress>>();
                }
            }
            List<CartItemModel> objcartitemmodel = new List<CartItemModel>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/Serviceswithcart/GetCartItemsByUserId/{actualUserId}");
                if (response.IsSuccessStatusCode)
                {
                    objcartitemmodel = await response.Content.ReadFromJsonAsync<List<CartItemModel>>();
                }
            }
             

            var model = new CheckoutViewModel
            {
                UserId = actualUserId,
                UserName = userAddresses.FirstOrDefault()?.FullName ?? "Guest",
                UserAddresses = userAddresses,
                CartItems = objcartitemmodel,
                BasePriceTotal = objcartitemmodel.Sum(x => x.BasePrice * x.Quantity),
                TaxTotal = objcartitemmodel.Sum(x => x.TaxTotal),
                ConvenienceFee = 50,
                Orderedby = orderedBy
            };

            return View("~/Views/Services/Checkout.cshtml",model);
        }
        public async Task<IActionResult> AddUserAddress(CheckoutViewModel useraddress)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.PostAsJsonAsync<CheckoutViewModel>("api/Serviceswithcart/adduseraadress", useraddress);


               
                  return  RedirectToAction("Checkout");
                
            }
        }
        public async Task<IActionResult> OrderSummary(int orderId)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/Serviceswithcart/GetOrderSummaryById/{orderId}");

                if (response.IsSuccessStatusCode)
                {
                    var summary = await response.Content.ReadFromJsonAsync<OrderSummaryModel>();
                    return View("~/Views/Services/Ordersummary.cshtml",summary);
                }

                TempData["Error"] = "Unable to fetch order summary.";
                return RedirectToAction("CartView");
            }
        }


    }
}
