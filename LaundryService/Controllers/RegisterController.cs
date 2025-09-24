using LaundryService.Models.LoginRegister;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;

namespace LaundryService.Controllers
{
    public class RegisterController : Controller
    {


        public async Task<IActionResult> RegisterUser(Registeruserview objuserdetails)
        {

            using var client = new HttpClient();
                {
                    client.BaseAddress = new Uri("https://localhost:7111");

                    //HTTP POST
                    var postTask = client.PostAsJsonAsync<Registeruserview>("api/Register/RegisterUser", objuserdetails);
                    postTask.Wait();

                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {

                    }
                    else
                    {
                        var errorContent = await result.Content.ReadAsStringAsync();

                    }
                }
            
                return View("~/Views/RegistrationSuccess.cshtml");
            
        }
    }
    
}
