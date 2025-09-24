using LaundryService.Models.Cart;
using LaundryService.Models.LoginRegister;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

namespace LaundryService.Controllers
{
    public class UserScreenController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/Users/Userscreen.cshtml");
        }
        public async Task<IActionResult> GetUserById(int userId)
        {
            UserDetails user = new UserDetails();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/UserScreen/getuserbyid/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<UserDetails>();
                    user = result;
                }
            }

            return PartialView("~/Views/Users/UserProfile.cshtml", user);
        }

        public async Task<IActionResult> GetUserAddressById(int userId)
        {
            List<UserAddress> objUserAddress = new List<UserAddress>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/UserScreen/getuseraddressbyid/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<UserAddress>>();
                    objUserAddress = result ?? new List<UserAddress>();
                }
            }

            return PartialView("~/Views/Users/UserAddress.cshtml", objUserAddress);
        }

        public async Task<IActionResult> EditUserprofile(UserDetails user, IFormFile ProfileImage)
        {
            if (ProfileImage != null && ProfileImage.Length > 0)
            {
                var fileName = ProfileImage.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files/ProfileImages", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ProfileImage.CopyToAsync(stream);
                }

                user.ProfileImage = "/Files/ProfileImages/" + fileName;
            }
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.PostAsJsonAsync("api/UserScreen/edituserprofile", user);

                postTask.Wait();

                var response = postTask.Result;
                if(response.IsSuccessStatusCode)
                {
                    return RedirectToAction("GetUserById",user.UserId);
                }
                var errorContent = await response.Content.ReadAsStringAsync();
                return Json(errorContent);
            }
        }
        public async Task<IActionResult> EditUserAddress(UserAddress user)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.PostAsJsonAsync("api/UserScreen/edituseraddress", user);

                postTask.Wait();

                var response = postTask.Result;
                return RedirectToAction("GetUserAddressById",user.UserId);
            }
        }
        public async Task<IActionResult> MyOrders()
        {
            int? userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            List<OrderSummaryModel> orders = new List<OrderSummaryModel>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/UserScreen/getordersbyuser/{userId}");

                if (response.IsSuccessStatusCode)
                {
                    orders = await response.Content.ReadFromJsonAsync<List<OrderSummaryModel>>();
                }
                else
                {
                    var errorContent = response.Content.ReadAsStringAsync();
                }
            }

            return PartialView("~/Views/Users/UserOrders.cshtml",orders);
        }
    }
}
