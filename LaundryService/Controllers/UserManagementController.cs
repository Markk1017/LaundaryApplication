using LaundryService.Models.LoginRegister;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using static LaundryService.CustomAttributes.enumsexample;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LaundryService.Controllers
{
    public class UserManagementController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var users = await GetAllUsers();
   
            return PartialView("~/Views/Admin/UserList.cshtml", users);
          
        }
        public async Task<IActionResult> getsearchinput()
        {
            var groupList = await Getallgroupss();

            var viewModel = new Searchcriteria();
            

            ViewBag.GroupList = new SelectList(groupList, "GroupId", "GroupName");

            return PartialView("~/Views/Admin/UserSearch.cshtml", viewModel);
        }
        public async Task<IActionResult> Adduserpopup()
        {
            var groupList = await Getallgroupss();
            var genderlist = await Getallgenders();

            var viewModel = new Admindashboard
            {
                Gender = genderlist,
                Groups = groupList
            };
            ViewBag.GenderList = new SelectList(genderlist, "GenderId", "GenderName");
            ViewBag.GroupList = new SelectList(groupList, "GroupId", "GroupName");
            return PartialView("~/Views/Admin/Addusers.cshtml");
        }
        
        public async Task<List<Registeruserview>> GetAllUsers()
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                
                var postTask =  client.GetAsync("api/UserManagement/getallusers");
                postTask.Wait();

                var response = postTask.Result;
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<Registeruserview>>();
                    return data ?? new List<Registeruserview>();
                }
            }
            return new List<Registeruserview>();
        }

        public async Task<List<Groups>> Getallgroupss()
        {
            List<Groups> groupList = new List<Groups>();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111"); 
                var postTask =   client.GetAsync("api/UserManagement/getallgroups");
                postTask.Wait();

                var response = postTask.Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<Groups>>();
                    groupList = data ?? new List<Groups>();
                }
            }
             return groupList;     
        }

        public async Task<List<Gender>> Getallgenders()
        {
            List<Gender> objgenderlist = new List<Gender>();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.GetAsync("api/UserManagement/getallgenders");
                postTask.Wait();

                var response = postTask.Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<Gender>>();
                    objgenderlist = data ?? new List<Gender>();
                }
            }
            return objgenderlist;
        }

        public async Task<IActionResult> GetUserById(int id)
        {
            Registeruserview user = new Registeruserview();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/UserManagement/getuserbyid/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<Registeruserview>();
                    user = result;
                }
            }

            var groupList = await Getallgroupss(); 
           
            ViewBag.GroupList = new SelectList(groupList, "GroupId", "GroupName");
            ViewBag.Mode = "Edit";
            ViewBag.id = id;
            return PartialView("~/Views/Admin/Addusers.cshtml", user);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(Registeruserview user)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.PostAsJsonAsync<Registeruserview>("api/UserManagement/adduser", user);
                //  var response = postTask.Result;
                ViewBag.Mode = "Add";
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");

                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Json($"API Error: {errorContent}");
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(Registeruserview user)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask =  client.PostAsJsonAsync("api/UserManagement/edituser", user);

                postTask.Wait();

                var response = postTask.Result;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask =  client.DeleteAsync($"api/UserManagement/deleteusers/{id}");
                postTask.Wait();

                var response = postTask.Result;

                return Json(response.IsSuccessStatusCode);
            }
        }

        //[HttpGet]
        //public async Task<IActionResult> Search(string searchTerm)
        //{
        //    using var client = new HttpClient();
        //    {
        //        client.BaseAddress = new Uri("https://localhost:7111");
        //        var postTask = client.GetAsync($"api/UserManagement/Search?searchTerm={searchTerm}");
        //        postTask.Wait();

        //        var response = postTask.Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var result = await response.Content.ReadFromJsonAsync<List<Registeruserview>>();
        //            return PartialView("~/Views/Admin/UserList.cshtml", result);
        //        }
        //        return PartialView("~/Views/Admin/UserList.cshtml", new List<Registeruserview>());
        //    }
        //}
        public async Task<IActionResult> SearchUsers(Searchcriteria objsearchinput)
        {
          //  Searchcriteria objSearchcriteria = new Searchcriteria();

            //objSearchcriteria.FullName = objsearchinput.UserDetails.UserdetailsModel.FullName;
            //objSearchcriteria.Email = objsearchinput.UserDetails.UserdetailsModel.Email;
            //objSearchcriteria.Phone = objsearchinput.UserDetails.UserdetailsModel.Phone;
            //objSearchcriteria.GroupId = objsearchinput.UserDetails.UserdetailsModel.GroupId;

            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.PostAsJsonAsync("api/UserManagement/searchusers", objsearchinput);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<Registeruserview>>();
                    return PartialView("~/Views/Admin/UserList.cshtml", result);
                }
                var errorText = await response.Content.ReadAsStringAsync();
                return PartialView("~/Views/Admin/UserList.cshtml", new List<Registeruserview>());
            }
        }
        public async Task<IActionResult> PaginatedUserList(string sortBy = "", bool isAsc = true, int page = 1, int pageSize = 10)
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7111"); 

            var request = new PaginationRequest
            {
                SortBy = sortBy,
                IsAsc = isAsc,
                Page = page,
                PageSize = pageSize
            };

            var response = await client.PostAsJsonAsync("api/UserManagement/paginatedusers", request);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<PaginatedResponse>();
                ViewBag.SortBy = sortBy;
                ViewBag.IsAsc = isAsc;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = data.TotalPages;
                ViewBag.Totalcount = data.Totalcount;
                return PartialView("~/Views/Admin/UserList.cshtml", data.Users);
            }

            return PartialView("~/Views/Admin/UserList.cshtml", new List<Registeruserview>());
        }

        public  JsonResult GetRolesFromApi(int groupId)
        {
            List<string> roles = new List<string>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");


                var objrequest = new { GroupId = groupId };

                var response = client.PostAsJsonAsync("api/UserManagement/GetRolesByGroupId", objrequest);

                //var response = client.PostAsJsonAsync("Login",  groupId );
                response.Wait();


                var result = response.Result;

                if (result.IsSuccessStatusCode)
                {
                    roles = result.Content.ReadFromJsonAsync<List<string>>().Result;
                    //  var roleIdStrings = roles.Select(id => id.ToString()).ToList();
                    // return roles ?? new List<string>();
                    // return Json(roles);
                    
                   
                }

                //else
                //{
                //   // return new List<string>();
                //}
                return Json(roles);


            }
        }
        public async Task<IActionResult> GroupRolePopup()
        {
          List<Roles> roles = new List<Roles>();
            List<Groups> groups = new List<Groups>();
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                HttpResponseMessage roleResponse = await client.GetAsync("api/UserManagement/getallroles");
                if (roleResponse.IsSuccessStatusCode)
                {
                    roles = await roleResponse.Content.ReadFromJsonAsync<List<Roles>>();
                }

               
                HttpResponseMessage groupResponse = await client.GetAsync("api/UserManagement/getallgroups");
                if (groupResponse.IsSuccessStatusCode)
                {
                    groups = await groupResponse.Content.ReadFromJsonAsync<List<Groups>>();
                }
            }
            var model = new GroupRoleViewModel
            {
                AllGroups = groups,
                AllRoles = roles
            };

            return PartialView("~/Views/Admin/GroupRolePopup.cshtml", model);
        }
     
        public async Task<IActionResult> SaveGroupRoles([FromBody] GroupRoleViewModel model)
        {
            var apimodel = new
            {
                GroupId = model.GroupId,
                SelectedRoleIds = model.SelectedRoleIds
            };
            using var client = new HttpClient();
            {
                    client.BaseAddress = new Uri("https://localhost:7111");

                    var response = await client.PostAsJsonAsync("api/UserManagement/savegrouproles", apimodel);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new { success = true });
                    }
                    else
                    {
                        var errorMsg = await response.Content.ReadAsStringAsync();
                        return Json(new { success = false, message = "API call failed: " + errorMsg });
                    }
            }
            
        }

    }
}
