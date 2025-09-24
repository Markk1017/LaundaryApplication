using LaundryService.Models.LoginRegister;
using LaundryService.Models.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LaundryService.Controllers
{

    public class ProductManagement : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await GetAllProducts();

            return PartialView("~/Views/Admin/ProductsList.cshtml", products);

        }
        public async Task<IActionResult> Openaddproducts()
        {

            var serviceslist = await getallServices();
            var subcategorylist = await getallsubcategories();

            var prodctssearchviewmodel = new ProductsDetails();


            ViewBag.ServicesList = new SelectList(serviceslist, "servicecategoryId", "CategoryName");
            ViewBag.SubCategoryList = new SelectList(subcategorylist, "SubCategoryId", "SubCategoryName");


            return PartialView("~/Views/Admin/AddProducts.cshtml", prodctssearchviewmodel);

        }
        
        public async Task<IActionResult> AddProduct(ProductsDetails model, IFormFile IconPath)
        {
            if (IconPath != null && IconPath.Length > 0)
            {
                var fileName = IconPath.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files/Icons", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await IconPath.CopyToAsync(stream);
                }

                model.IconPath = "/Uploads/Icons/" + fileName;
            }
 
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7111");

            var response = await client.PostAsJsonAsync("api/ProductManagement/addProduct", model);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public async Task<IActionResult> getservicesinload()
        {
            var serviceslist = await getallServices();

            return PartialView("~/Views/Admin/ServicesList.cshtml", serviceslist);

        }

        public async Task<IActionResult> getsubcategoriesinload()
        {
            var subcategorylist = await getallsubcategories();

            return PartialView("~/Views/Admin/SubCategoryList.cshtml", subcategorylist);

        }
        public async Task<IActionResult> addservicesscreeninload()
        {
            var model = new Services();

            return PartialView("~/Views/Admin/AddServices.cshtml", model);

        }
        public async Task<IActionResult> addsubcategoryscreeninload()
        {
            var serviceList = await getallServicesinsubcategoryload();
            
            var objmodel = new SubCategory();

            ViewBag.listofservices = new SelectList(serviceList, "ServiceCategoryId", "CategoryName");

            return PartialView("~/Views/Admin/AddSubCategory.cshtml", objmodel);

        }
        public async Task<IActionResult> getproductssearchinput()
        {
            var serviceslist = await getallServices();
            var subcategorylist = await getallsubcategories();

            var prodctssearchviewmodel = new productsSearchinputs();


            ViewBag.ServicesList = new SelectList(serviceslist, "servicecategoryId", "CategoryName");
            ViewBag.SubCategoryList = new SelectList(subcategorylist, "SubCategoryId", "SubCategoryName");

            return PartialView("~/Views/Admin/ProductsSearch.cshtml", prodctssearchviewmodel);
        }
        public async Task<List<ProductsDetails>> GetAllProducts()
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");

                var postTask = client.GetAsync("api/ProductManagement/getallProduct");
                postTask.Wait();

                var response = postTask.Result;
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<ProductsDetails>>();
                    return data ?? new List<ProductsDetails>();
                }
            }
            return new List<ProductsDetails>();
        }

        public async Task<List<ProductsDetails>> GetAllProductswithQuantityForAddtoCart()
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");

                var postTask = client.GetAsync("api/ProductManagement/getallProductwithquantityforaddtocart");
                postTask.Wait();

                var response = postTask.Result;
                if (response.IsSuccessStatusCode)
                {

                    var data = await response.Content.ReadFromJsonAsync<List<ProductsDetails>>();
                    return data ?? new List<ProductsDetails>();
                }
            }
            return new List<ProductsDetails>();
        }
        public async Task<List<Services>> getallServices()
        {
            List<Services> objServiceslist = new List<Services>();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.GetAsync("api/ProductManagement/getallservices");
                postTask.Wait();

                var response = postTask.Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<Services>>();
                    objServiceslist = data ?? new List<Services>();
                }
            }
            return objServiceslist;

        }
        public async Task<List<SubCategory>> getallsubcategories()
        {

            List<SubCategory> objSubCategorylist = new List<SubCategory>();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.GetAsync("api/ProductManagement/getallsubcategories");
                postTask.Wait();

                var response = postTask.Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<SubCategory>>();
                    objSubCategorylist = data ?? new List<SubCategory>();
                }
            }
            return objSubCategorylist;

        }
        public async Task<List<Services>> getallServicesinsubcategoryload()
        {
            List<Services> objSubCategory = new List<Services>();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.GetAsync("api/ProductManagement/getallservicesinsubcategoryload");
                postTask.Wait();

                var response = postTask.Result;

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<Services>>();
                    objSubCategory = data ?? new List<Services>();
                }
            }
            return objSubCategory;
        }
        public async Task<IActionResult> SearchProducts(productsSearchinputs objsearchinput, int page = 1, string sortBy = "ItemName", bool isAsc = true)
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7111");

            var response = await client.PostAsJsonAsync("api/ProductManagement/SearchProducts", objsearchinput);
            if (response.IsSuccessStatusCode)
            {
                var allResults = await response.Content.ReadFromJsonAsync<List<ProductsDetails>>() ?? new List<ProductsDetails>();

                // Sorting
                switch (sortBy)
                {
                    case "ItemName":
                        allResults = isAsc ? allResults.OrderBy(x => x.ItemName).ToList()
                                           : allResults.OrderByDescending(x => x.ItemName).ToList();
                        break;
                    case "Price":
                        allResults = isAsc ? allResults.OrderBy(x => x.Price).ToList()
                                           : allResults.OrderByDescending(x => x.Price).ToList();
                        break;
                    case "TotalPrice":
                        allResults = isAsc ? allResults.OrderBy(x => x.TotalPrice).ToList()
                                           : allResults.OrderByDescending(x => x.TotalPrice).ToList();
                        break;
                    case "CategoryName":
                        allResults = isAsc ? allResults.OrderBy(x => x.CategoryName).ToList()
                                           : allResults.OrderByDescending(x => x.CategoryName).ToList();
                        break;
                    default:
                        allResults = isAsc ? allResults.OrderBy(x => x.ItemName).ToList()
                                           : allResults.OrderByDescending(x => x.ItemName).ToList();
                        break;
                }


                // Pagination
                int pageSize = 10;
                var pagedData = allResults.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                ViewBag.TotalPages = (int)Math.Ceiling((double)allResults.Count / pageSize);
                ViewBag.CurrentPage = page;
                ViewBag.SortBy = sortBy;
                ViewBag.IsAsc = isAsc;
                ViewBag.IsSearch = true;

               
                
                ViewBag.PageSize = pageSize;
                
              
                ViewBag.Totalcount = allResults.Count;
               
                return PartialView("~/Views/Admin/ProductsList.cshtml", pagedData);
            }

            
            return PartialView("~/Views/Admin/ProductsList.cshtml", new List<ProductsDetails>());
        }

        public async Task<IActionResult> Addservices(Services objaddservices)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.PostAsJsonAsync<Services>("api/ProductManagement/addservices", objaddservices);

                ViewBag.serviceMode = "Edit";
                if (response.IsSuccessStatusCode)
                {
                    return Ok();

                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Json($"API Error: {errorContent}");
                }
            }

        }
        public async Task<IActionResult> GetservicebyId(int id)
        {
            Services objServices = new Services();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/ProductManagement/getservicebyid/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<Services>();
                    objServices = result;
                }
            }


            ViewBag.serviceMode = "Edit";
            
            return PartialView("~/Views/Admin/AddServices.cshtml", objServices);
        }
        public async Task<IActionResult> EditService(Services ojservices)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.PostAsJsonAsync("api/ProductManagement/editservices", ojservices);

                postTask.Wait();

                var response = postTask.Result;
                return Ok();
            }
        }


        public async Task<IActionResult> DeleteService(int id)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.DeleteAsync($"api/ProductManagement/deleteservices/{id}");
                postTask.Wait();

                var response = postTask.Result;

                return Json(response.IsSuccessStatusCode);
            }
           
        }
        public async Task<IActionResult> Addsubcategory(SubCategory objSubCategory)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.PostAsJsonAsync<SubCategory>("api/ProductManagement/addsubcategory", objSubCategory);

                ViewBag.subcategoryMode = "Add";
                if (response.IsSuccessStatusCode)
                {
                    return Ok();

                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Json($"API Error: {errorContent}");
                }
            }

        }
        public async Task<IActionResult> GetsubcategorybyIdforaddproducts(int id)
        {
            SubCategory objSubCategory = new SubCategory();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/ProductManagement/getsubcategorybyid/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<SubCategory>();
                    objSubCategory = result;

                }
            }  
             return Json(objSubCategory);
        }
        public async Task<IActionResult> GetsubcategorybyId(int id)
        {
            SubCategory objSubCategory = new SubCategory();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var response = await client.GetAsync($"api/ProductManagement/getsubcategorybyid/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<SubCategory>();
                    objSubCategory = result;
                }
            }

            var serviceList = await getallServices(); 
            ViewBag.serviceList = new SelectList(serviceList, "servicecategoryId", "CategoryName");

            ViewBag.subcategoryMode = "Edit";

            return PartialView("~/Views/Admin/AddSubCategory.cshtml", objSubCategory);
        }
        public async Task<IActionResult> EditSubcategory(SubCategory objSubCategory)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.PostAsJsonAsync("api/ProductManagement/editsubcategory", objSubCategory);

                postTask.Wait();

                var response = postTask.Result;
                return Ok();
            }
        }


        public async Task<IActionResult> DeleteSubcategory(int id)
        {
            using var client = new HttpClient();
            {
                client.BaseAddress = new Uri("https://localhost:7111");
                var postTask = client.DeleteAsync($"api/ProductManagement/deletesubcategory/{id}");
                postTask.Wait();

                var response = postTask.Result;

                return Json(response.IsSuccessStatusCode);
            }

        }

        public async Task<IActionResult> PaginatedProductsList(string sortBy = "", bool isAsc = true, int page = 1, int pageSize = 10)
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7111");

            var request = new ProductsPaginationRequest
            {
                SortBy = sortBy,
                IsAsc = isAsc,
                Page = page,
                PageSize = pageSize
            };

            var response = await client.PostAsJsonAsync("api/ProductManagement/paginatedproducts", request);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<ProductsPaginatedResponse>();
                ViewBag.SortBy = sortBy;
                ViewBag.IsAsc = isAsc;
                ViewBag.PageSize = pageSize;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = data.TotalPages;
                ViewBag.Totalcount = data.Totalcount;
                ViewBag.IsSearch = false;
                return PartialView("~/Views/Admin/ProductsList.cshtml", data.Products);
            }

            return PartialView("~/Views/Admin/ProductsList.cshtml", new List<ProductsDetails>());
        }


        public async Task<IActionResult> AddSubCategory()
        {
            // Fetch the list of services using your existing method
            var serviceList = await getallServicesinsubcategoryload();

            // Populate the ViewBag with the correct SelectList for the dropdown
            ViewBag.listofservices = new SelectList(serviceList, "ServiceCategoryId", "CategoryName");

            // Set the mode for the view
            ViewBag.subcategoryMode = "Add";

            // Pass an empty SubCategory model to the view
            return View(new SubCategory());
        }
    }

}