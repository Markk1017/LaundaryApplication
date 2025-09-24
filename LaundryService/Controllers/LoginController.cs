using LaundryService.CustomAttributes;
using LaundryService.Models.LoginRegister;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace LaundryService.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Loginpage()
        {
            return View("~/Views/Login/Login.cshtml");
        }
        public IActionResult Loginbutton()
        {
            return View();
        }
        public async Task<IActionResult> Createaccount()
        {
            UserManagementController objuserManagementController = new UserManagementController();  
            var genderlist = await objuserManagementController.Getallgenders();
            var viewModel = new Registeruserview
            {
                Gender = genderlist,
                
            };
            ViewBag.GenderList = new SelectList(genderlist, "GenderId", "GenderName");
            
            return View("~/Views/Register/Register.cshtml",viewModel);
        }
       

        private readonly IMemoryCache _memoryCache;

        public LoginController(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }
        public async Task<IActionResult> Login(Loginuser objLoginuser)
        {

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");

                var postTask = client.PostAsJsonAsync<Loginuser>("api/Login/Login", objLoginuser);
                postTask.Wait();

                var result = postTask.Result;

                if (result.IsSuccessStatusCode)
                {
                    var user = await result.Content.ReadFromJsonAsync<UserDetails>();

                    if (user != null)
                    {
                        var identity = new ClaimsIdentity(new[]
                         {
                            new Claim(ClaimTypes.Name,user.FullName)
                            }, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);
                        var login = HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);


                        HttpContext.Session.SetString("UserName", user.FullName);
                        HttpContext.Session.SetString("UserEmail", user.Email);
                        HttpContext.Session.SetInt32("GroupId", user.GroupId);
                        HttpContext.Session.SetInt32("UserId", user.UserId);


                        string cacheKey = $"GroupRoles_{user.GroupId}";
                        if (!_memoryCache.TryGetValue(cacheKey, out List<string> roles))
                        {
                            int groupid = user.GroupId;
                            // Fetch roles from API asynchronously
                            roles = await GetRolesFromApi(groupid);

                            // Cache roles with no expiration (priority NeverRemove)
                            var cacheEntryOptions = new MemoryCacheEntryOptions()
                                .SetPriority(CacheItemPriority.NeverRemove);

                            _memoryCache.Set(cacheKey, roles, cacheEntryOptions);
                        }





                        if (user.GroupId == (int)enumsexample.Groupid.Admin)
                        {
                            return RedirectToAction("Dashboard", "AdminScreen");
                        }
                        else if (user.GroupId == (int)enumsexample.Groupid.Manager)
                        {
                            return RedirectToAction("Dashboard", "AdminScreen");
                        }
                        else if (user.GroupId == (int)enumsexample.Groupid.Employees)
                        {
                            return RedirectToAction("Index", "EmployeeScreen");
                        }
                        else if (user.GroupId == (int)enumsexample.Groupid.Customers)
                        {
                           // return RedirectToAction("OpenServiceCatalog", "Serviceswithcart");
                            return RedirectToAction("Index", "UserScreen");
                        }
                        {
                            return View();
                        }
                    }
                    else
                    {
                        var errorContent = await result.Content.ReadAsStringAsync();

                        ViewBag.ErrorMessage = "Error reading user data.";
                        return View();
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid login credentials";
                    return View(); // return to login view with error
                }
            }
        }

        private async Task<List<string>> GetRolesFromApi(int groupId)
        {
            List<string> roles = new List<string>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                // var response = client.GetAsync($"api/roles/group/{groupId}").Result;

                var requestBody = new { GroupId = groupId };

                var response =  client.PostAsJsonAsync("api/Login/GetRolesByGroupId", requestBody);

                //var response = client.PostAsJsonAsync("Login",  groupId );
                response.Wait();
                

                var result = response.Result;

                if (result.IsSuccessStatusCode)
                {
                    roles = result.Content.ReadFromJsonAsync<List<string>>().Result;
                    return roles ?? new List<string>();
                }
                else
                {
                    return new List<string>();
                }
            
            }

          
        }

    }
}
