using LaundryserviceAPI.Models;
using LaundryserviceAPI.Models.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LaundryserviceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductManagement : Controller
    {
        private string connectionString = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";

        [HttpGet]
        [Route("getallProduct")]
        public IActionResult GetAllProducts()
        {
            List<ProductsDetails> objproducts = new List<ProductsDetails>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllProductsWithTax", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    objproducts.Add(new ProductsDetails
                    {
                        ItemId = reader["ItemId"] != DBNull.Value ? Convert.ToInt32(reader["ItemId"]) : 0,
                        CategoryName = reader["CategoryName"]?.ToString() ?? string.Empty,
                        SubCategoryName = reader["SubCategoryName"]?.ToString() ?? string.Empty,
                        ItemName = reader["ItemName"]?.ToString() ?? string.Empty,

                        Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                        IconPath = reader["IconPath"]?.ToString() ?? string.Empty,
                        SubCategoryId = reader["SubCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["SubCategoryId"]) : 0,

                        TotalTaxRate = reader["TotalTaxRate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalTaxRate"]), 2) : 0,
                        TotalTaxAmount = reader["TotalTaxAmount"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalTaxAmount"]), 2) : 0,
                        TotalPrice = reader["TotalPrice"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalPrice"]), 2) : 0
                    });

                  
                }
                con.Close();
                return Ok(objproducts);
            }

        }

        [HttpGet]
        [Route("getallProductwithquantityforaddtocart")]
        public IActionResult GetAllProductswithQuantityForAddtoCart()
        {
            Dictionary<int, ProductsDetails> productDict = new Dictionary<int, ProductsDetails>();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllProductsWithTaxandquantity", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int itemId = reader["ItemId"] != DBNull.Value ? Convert.ToInt32(reader["ItemId"]) : 0;

                    if (!productDict.ContainsKey(itemId))
                    {
                     
                        productDict[itemId] = new ProductsDetails
                        {
                            ItemId = itemId,
                            CategoryName = reader["CategoryName"]?.ToString() ?? string.Empty,
                            SubCategoryName = reader["SubCategoryName"]?.ToString() ?? string.Empty,
                            ItemName = reader["ItemName"]?.ToString() ?? string.Empty,
                            Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                            IconPath = reader["IconPath"]?.ToString() ?? string.Empty,
                            SubCategoryId = reader["SubCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["SubCategoryId"]) : 0,
                            TotalTaxRate = reader["TotalTaxRate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalTaxRate"]), 2) : 0,
                            TotalTaxAmount = reader["TotalTaxAmount"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalTaxAmount"]), 2) : 0,
                            TotalPrice = reader["TotalPrice"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalPrice"]), 2) : 0,
                            AvailableQuantities = new List<QuantityAttribute>()
                        };
                    }

                    
                    if (reader["QuantityId"] != DBNull.Value)
                    {
                        productDict[itemId].AvailableQuantities.Add(new QuantityAttribute
                        {
                            QuantityId = Convert.ToInt32(reader["QuantityId"]),
                            QuantityLabel = reader["QuantityLabel"]?.ToString() ?? string.Empty,
                            QuantityValue = reader["QuantityValue"] != DBNull.Value ? Convert.ToDecimal(reader["QuantityValue"]) : 0
                        });
                    }
                }

                con.Close();
                return Ok(productDict.Values.ToList());
            }
        }

        [HttpPost]
        [Route("addproduct")]
        public async Task<IActionResult> AddProduct(ProductsDetails model)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("AddProduct", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                
                cmd.Parameters.AddWithValue("@SubCategoryId", model.SubCategoryId);
                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Price", model.Price);
                cmd.Parameters.AddWithValue("@IconPath", model.IconPath);
                con.Close();
            }
           
            return Ok(new { success = true, message = "Product added successfully" });
        }

        [HttpGet]
        [Route("getallservices")]
        public IActionResult GetAllServices()
        {
            List<Services> objServices = new List<Services>();


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ServiceCategoryId, CategoryName,ServiceDescription FROM ServiceCategory", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    objServices.Add(new Services
                    {
                        servicecategoryId = Convert.ToInt32(reader["servicecategoryId"]),
                        CategoryName = reader["CategoryName"].ToString(),
                        ServiceDescription = reader["ServiceDescription"].ToString()
                    });

                }
                conn.Close();
            }

            return Ok(objServices);
        }

        [HttpGet]
        [Route("getallservicesinsubcategoryload")]
        public IActionResult GetAllServicesinsubcategoryload()
        {
            List<Services> objSubCategory = new List<Services>();


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ServiceCategoryId, CategoryName FROM ServiceCategory", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    objSubCategory.Add(new Services
                    {
                        servicecategoryId = Convert.ToInt32(reader["servicecategoryId"]),
                        CategoryName = reader["CategoryName"].ToString(),
                      
                    });

                }
                conn.Close();
            }

            return Ok(objSubCategory);
        }

        [HttpGet]
        [Route("getallsubcategories")]
        public IActionResult GetAllSubcategories()
        {
            List<Services> objSubCategory = new List<Services>();


            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllSubCategories", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {

                    objSubCategory.Add(new Services
                    {
                        SubCategoryId = Convert.ToInt32(reader["SubCategoryId"]),
                        SubCategoryName = reader["SubCategoryName"].ToString(),
                        CategoryName = reader["CategoryName"].ToString(),
                        servicecategoryId = Convert.ToInt32(reader["ServiceCategoryId"])
                    });
                }
                conn.Close();
            }

            return Ok(objSubCategory);
        }
        [HttpPost]
        [Route("searchproducts")]
        public IActionResult SearchProducts(productsSearchinputs objsearchinput)
        {
            List<ProductsDetails> objProductsDetails = new List<ProductsDetails>();



            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SearchProductsinputs", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                
                cmd.Parameters.AddWithValue("@ItemName", objsearchinput.ItemName ?? "");
                cmd.Parameters.AddWithValue("@ServiceCategoryId", objsearchinput.ServiceCategoryId );
                cmd.Parameters.AddWithValue("@SubCategoryId", objsearchinput.SubCategoryId);
              

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    objProductsDetails.Add(new ProductsDetails
                    {
                        ItemId = Convert.ToInt32(reader["ItemId"]),
                        CategoryName = reader["CategoryName"].ToString(),
                        SubCategoryName = reader["SubCategoryName"].ToString(),
                        ItemName = reader["ItemName"].ToString(),

                        Price = Convert.ToDecimal(reader["Price"]),
                        IconPath = reader["IconPath"].ToString(),
                        SubCategoryId = Convert.ToInt32(reader["SubCategoryId"]),

                        TotalTaxRate = Math.Round(Convert.ToDecimal(reader["TotalTaxRate"]), 2),
                        TotalTaxAmount = Math.Round(Convert.ToDecimal(reader["TotalTaxAmount"]), 2),
                        TotalPrice = Math.Round(Convert.ToDecimal(reader["TotalPrice"]), 2),

                    });
                }
                con.Close();
            }

            return Ok(objProductsDetails);
        }
        [HttpPost]
        [Route("addservices")]
        public async Task<IActionResult> AddServices(Services objaddservices)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Addservices", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CategoryName", objaddservices.CategoryName);
                cmd.Parameters.AddWithValue("@ServiceDescription", objaddservices.ServiceDescription);
                
               
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }
        [HttpGet]
        [Route("getservicebyid/{serviceid}")]
        public IActionResult GetservicebyId(int serviceid)
        {
            Services objgetServices = new Services();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Getservicebyid", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceCategoryId", serviceid);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {


                    objgetServices.servicecategoryId = Convert.ToInt32(reader["servicecategoryId"]);
                    objgetServices.CategoryName = reader["CategoryName"].ToString();
                    objgetServices.ServiceDescription = reader["ServiceDescription"].ToString();
                        
                    }
                }
            }

            return Ok(objgetServices);
        }


        [HttpPost]
        [Route("editservices")]
        public IActionResult EditServices(Services Services)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("updateservices", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@servicecategoryId", Services.servicecategoryId);
                cmd.Parameters.AddWithValue("@CategoryName", Services.CategoryName);
                cmd.Parameters.AddWithValue("@ServiceDescription", Services.ServiceDescription);
                
               

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }

        [HttpDelete]
        [Route("deleteservices/{id}")]
        public IActionResult DeleteServices(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Deleteservice", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@servicecategoryId", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }

        [HttpPost]
        [Route("addsubcategory")]
        public async Task<IActionResult> AddSubcategory(SubCategory objSubCategory)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Addsubcategory", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@servicecategoryId", objSubCategory.serviceCategoryId);
                cmd.Parameters.AddWithValue("@SubCategoryName", objSubCategory.SubCategoryName);


                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }
        [HttpGet]
        [Route("getsubcategorybyid/{subcategoryid}")]
        public IActionResult Getsubcategory(int subcategoryid)
        {
            SubCategory objgetServices = new SubCategory();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("Getsubcategoryid", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SubCategoryId", subcategoryid);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {


                        objgetServices.SubCategoryId = Convert.ToInt32(reader["SubCategoryId"]);
                        objgetServices.SubCategoryName = reader["SubCategoryName"].ToString();
                        objgetServices.serviceCategoryId = Convert.ToInt32(reader["servicecategoryId"]);
                        objgetServices.CategoryName = reader["CategoryName"].ToString();

                    }
                }
            }

            return Ok(objgetServices);
        }


        [HttpPost]
        [Route("editsubcategory")]
        public IActionResult EditSubcategory(SubCategory SubCategory)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@servicecategoryId", SubCategory.serviceCategoryId);
                cmd.Parameters.AddWithValue("@CategoryName", SubCategory.CategoryName);
                



                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }

        [HttpDelete]
        [Route("deletesubcategory/{subcategoryid}")]
        public IActionResult DeleteSubcategory(int subcategoryid)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@servicecategoryId", subcategoryid);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }
        [HttpPost]
        [Route("paginatedproducts")]
        public IActionResult GetPaginatedProducts(ProductsPaginationRequest request)
        {
            List<ProductsDetails> objProductsDetails = new List<ProductsDetails>();
            int totalCount = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllProductspagination", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Page", request.Page);
                cmd.Parameters.AddWithValue("@PageSize", request.PageSize);
                cmd.Parameters.AddWithValue("@SortBy", request.SortBy ?? "CategoryName");
                cmd.Parameters.AddWithValue("@SortDirection", request.IsAsc ? "ASC" : "DESC");

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        objProductsDetails.Add(new ProductsDetails
                        {
                            ItemId = reader["ItemId"] != DBNull.Value ? Convert.ToInt32(reader["ItemId"]) : 0,
                            CategoryName = reader["CategoryName"]?.ToString() ?? string.Empty,
                            SubCategoryName = reader["SubCategoryName"]?.ToString() ?? string.Empty,
                            ItemName = reader["ItemName"]?.ToString() ?? string.Empty,

                            Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                            IconPath = reader["IconPath"]?.ToString() ?? string.Empty,
                            SubCategoryId = reader["SubCategoryId"] != DBNull.Value ? Convert.ToInt32(reader["SubCategoryId"]) : 0,

                            TotalTaxRate = reader["TotalTaxRate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalTaxRate"]), 2) : 0,
                            TotalTaxAmount = reader["TotalTaxAmount"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalTaxAmount"]), 2) : 0,
                            TotalPrice = reader["TotalPrice"] != DBNull.Value ? Math.Round(Convert.ToDecimal(reader["TotalPrice"]), 2) : 0
                        });


                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        totalCount = Convert.ToInt32(reader["TotalCount"]);
                    }
                    con.Close();
                }

            }
           
            var response = new ProductsPaginatedResponse
            {
                Products = objProductsDetails,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                CurrentPage = request.Page,
                Totalcount = totalCount
            };

            return Ok(response);
        }
    }
}
