using LaundryService.CustomAttributes;
using LaundryService.Models.Cart;
using LaundryService.Models.LoginRegister;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;

using static LaundryService.CustomAttributes.enumsexample;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LaundryService.Controllers
{
    public class AdminScreenController : Controller
    {
       

        // user.Identity.IsAuthenticated
        [CustomGroupAuthorize("AccessAdminDashboard")]
        //  [CustomGroupAuthorize(Enum.GetName(enumsexample.Roles.AccessAdminDashboard))]
        //[CustomGroupAuthorize(nameof(enumsexample.Roles.AccessAdminDashboard))] // gives value of enum
      
        public IActionResult Dashboard()
        {
            int? groupId = HttpContext.Session.GetInt32("GroupId");

            if (groupId != (int)enumsexample.Groupid.Admin && groupId != (int)enumsexample.Groupid.Manager)
            {
              
                return RedirectToAction("Loginpage", "Login");
            }

            return View("~/Views/Admin/AdminScreen.cshtml");
        }
        public  IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> OrdersList(string sortBy = "", bool isAsc = false, int page = 1, int pageSize = 10)
        {
           
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");

                var request = new PaginationRequest
                {
                    SortBy = sortBy,
                    IsAsc = isAsc,
                    Page = page,
                    PageSize = pageSize
                };
                var response = await client.PostAsJsonAsync("api/AdminScreen/getallordersadminside", request);
              
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<PaginatedResponse>();
                    ViewBag.SortBy = sortBy;
                    ViewBag.IsAsc = isAsc;
                    ViewBag.PageSize = pageSize;
                    ViewBag.CurrentPage = page;
                    ViewBag.TotalPages = data.TotalPages;
                    ViewBag.Totalcount = data.Totalcount;
                    return PartialView("~/Views/Admin/OrderList.cshtml", data.ordersummary);
                }
                var errorcontent =  await response.Content.ReadAsStringAsync();
                return PartialView("~/Views/Admin/OrderList.cshtml", new List<OrderSummaryModel>());
            }
        }
       
         public  JsonResult ChangeOrderStatus(int OrderId, string OrderStatus)
        {

            using (var client = new HttpClient())
            {
                var data = new
                {
                    OrderId = OrderId,
                    OrderStatus = OrderStatus
                };
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = client.PostAsJsonAsync("api/AdminScreen/UpdateStatus", data).Result;
                
                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true });
                }
                else
                {
                    var errorcontent =  response.Content.ReadAsStringAsync();
                }
            }
            
            return Json(new { success = false });
        }

        public async Task<IActionResult> Getsearchorderinput()
        {
            ViewBag.StatusList = new List<SelectListItem>
            {
               new SelectListItem { Value = "Pending", Text = "Pending" },
                new SelectListItem { Value = "Accepted", Text = "Accepted" },
               new SelectListItem { Value = "AssignedForPickUp", Text = "Assigned For PickUp" },
             new SelectListItem { Value = "PickedUp", Text = "PickedUp" },
               new SelectListItem { Value = "InProgress", Text = "InProgress" },
               new SelectListItem { Value = "Completed", Text = "Completed" },
                new SelectListItem { Value = "AssignedForDelivery", Text = "Assigned For Delivery" },
               new SelectListItem { Value = "OntheWay", Text = "OntheWay" },
               new SelectListItem { Value = "Delivered", Text = "Delivered" },
                new SelectListItem { Value = "Cancelled", Text = "Cancelled" }
           };

            return PartialView("~/Views/Admin/OrderSearch.cshtml", new SearchOrderCriteria());
        }
        public async Task<IActionResult> SearchOrders(SearchOrderCriteria objsearchorderinput)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.PostAsJsonAsync("api/AdminScreen/searchorders", objsearchorderinput);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<OrderSummaryModel>>();
                    return PartialView("~/Views/Admin/OrderList.cshtml", result);
                }
                var errorText = await response.Content.ReadAsStringAsync();
                return PartialView("~/Views/Admin/OrderList.cshtml", new List<OrderSummaryModel>());
            }
        }
    }
}
