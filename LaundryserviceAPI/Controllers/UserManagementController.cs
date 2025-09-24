using LaundryserviceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using System.Data;
using System.Data.SqlClient;
using static LaundryserviceAPI.Controllers.LoginController;



namespace LaundryserviceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController : Controller
    {
        private string connectionString = "Data Source=KILLMACHINE;Initial Catalog= Laundry Service;Integrated Security=False;Persist Security Info=False;User ID=sa;Password=password123";

        [HttpGet]
        [Route("getallusers")]
        public IActionResult GetAllUsers()
        {
            List<Registeruserview> objusers = new List<Registeruserview>();
           
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllUsersWithAddress", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    UserDetails objuserdetails = new UserDetails
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        FullName = reader["FullName"].ToString(),
                        Age = Convert.ToInt32(reader["Age"]),
                        GenderName = reader["GenderName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        AlternatePhone = reader["AlternatePhone"].ToString(),
                        ProfileImage = reader["ProfileImage"].ToString()
                    };

                    UserAddress objuserAddress = new UserAddress
                    {
                        AddressLine1 = reader["AddressLine1"].ToString(),
                        AddressLine2 = reader["AddressLine2"].ToString(),
                        City = reader["City"].ToString(),
                        State = reader["State"].ToString(),
                        PostalCode = Convert.ToInt32(reader["PostalCode"]),
                        Country = reader["Country"].ToString(),
                        AddressType = reader["AddressType"].ToString(),
                        IsPrimary = Convert.ToBoolean(reader["IsPrimary"])
                    };

                    objusers.Add(new Registeruserview
                    {
                        UserdetailsModel = objuserdetails,
                        Address = objuserAddress
                    });
                }
                con.Close();
            }

            return Ok(objusers);
        }
        [HttpGet]
        [Route("getallgroups")]
        public IActionResult GetAllGroups()
        {
            List<Groups> groups = new List<Groups>();
            

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT GroupId, GroupName FROM Groups", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    groups.Add(new Groups
                    {
                        GroupId = Convert.ToInt32(reader["GroupId"]),
                        GroupName = reader["GroupName"].ToString()
                    });
                }
                conn.Close();
            }

            return Ok(groups);
        }

        [HttpGet]
        [Route("getallgenders")]
        public IActionResult GetAllGenders()
        {
            List<Gender> objgender = new List<Gender>();


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT GenderId, GenderName FROM Gender", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    objgender.Add(new Gender
                    {
                        GenderId = Convert.ToInt32(reader["GenderId"]),
                        GenderName = reader["GenderName"].ToString()
                    });
                }
                conn.Close();
            }

            return Ok(objgender);
        }

        [HttpGet]
        [Route("getallroles")]
        public IActionResult GetAllRoles()
        {
            List<Roles> roles = new List<Roles>();


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT RoleId, RoleName, Description FROM Roles", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    roles.Add(new Roles
                    {
                        RoleId = Convert.ToInt32(reader["RoleId"]),
                        RoleName = reader["RoleName"].ToString(),
                        RoleDescription = reader["Description"].ToString()
                    });
                }
                conn.Close();
            }

            return Ok(roles);
        }
        public class groupinput
        {
            public int GroupId { get; set; }
        }

        [HttpPost]
        [Route("GetRolesByGroupId")]
        public IActionResult GetRolesByGroupId(groupinput objrequest)
        {
            var roles = new List<string>();
            using (SqlConnection objsqlconnection = new SqlConnection(connectionString))
            {
                using (SqlCommand objsqlcommand = new SqlCommand("Getrolesid", objsqlconnection))
                {

                    objsqlcommand.CommandType = CommandType.StoredProcedure;
                    objsqlcommand.Parameters.AddWithValue("@GroupId", objrequest.GroupId);


                    objsqlconnection.Open();
                    SqlDataReader reader = objsqlcommand.ExecuteReader();


                    while (reader.Read())
                    {
                        roles.Add(reader["RoleId"].ToString());
                    }
                }
            }

            return Ok(roles);
        }
        [HttpPost]
        [Route("adduser")]
        public async Task<IActionResult> AddUser( Registeruserview user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("AddUsersadminside", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FullName", user.UserdetailsModel.FullName);
                cmd.Parameters.AddWithValue("@Age", user.UserdetailsModel.Age);
                cmd.Parameters.AddWithValue("@Email", user.UserdetailsModel.Email);
                cmd.Parameters.AddWithValue("@Password", user.UserdetailsModel.Password);
                cmd.Parameters.AddWithValue("@Phone", user.UserdetailsModel.Phone);
                cmd.Parameters.AddWithValue("@AlternatePhone", user.UserdetailsModel.AlternatePhone ?? "");
                cmd.Parameters.AddWithValue("@ProfileImage", user.UserdetailsModel.ProfileImage ?? "");
                cmd.Parameters.AddWithValue("@GroupId", user.UserdetailsModel.GroupId);
                cmd.Parameters.AddWithValue("@GenderId", user.UserdetailsModel.GenderId);

                cmd.Parameters.AddWithValue("@AddressLine1", user.Address.AddressLine1);
                cmd.Parameters.AddWithValue("@AddressLine2", user.Address.AddressLine2 ?? "");
                cmd.Parameters.AddWithValue("@City", user.Address.City);
                cmd.Parameters.AddWithValue("@State", user.Address.State);
                cmd.Parameters.AddWithValue("@PostalCode", user.Address.PostalCode);
                cmd.Parameters.AddWithValue("@Country", user.Address.Country ?? "India");
                cmd.Parameters.AddWithValue("@AddressType", user.Address.AddressType ?? "Home");
                cmd.Parameters.AddWithValue("@IsPrimary", user.Address.IsPrimary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }

        [HttpGet]
        [Route("getuserbyid/{id}")]
        public IActionResult GetUserById(int id)
        {
            Registeruserview userView = new Registeruserview();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetUserByIdAdmin", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", id);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        userView.UserdetailsModel = new UserDetails
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            FullName = reader["FullName"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),
                            Email = reader["Email"].ToString(),
                            Password = reader["Password"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            AlternatePhone = reader["AlternatePhone"]?.ToString(),
                            ProfileImage = reader["ProfileImage"]?.ToString(),
                            GroupId = Convert.ToInt32(reader["GroupId"])
                        };

                        userView.Address = new UserAddress
                        {
                            AddressLine1 = reader["AddressLine1"].ToString(),
                            AddressLine2 = reader["AddressLine2"]?.ToString(),
                            City = reader["City"].ToString(),
                            State = reader["State"].ToString(),
                            PostalCode = Convert.ToInt32(reader["PostalCode"]),
                            Country = reader["Country"]?.ToString(),
                            AddressType = reader["AddressType"]?.ToString(),
                            IsPrimary = Convert.ToBoolean(reader["IsPrimary"])
                        };
                    }
                }
            }

            return Ok(userView);
        }


        [HttpPost]
        [Route("edituser")]
        public IActionResult EditUser(Registeruserview user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("UpdateUsersWithAddress", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

              cmd.Parameters.AddWithValue("@UserId", user.UserdetailsModel.UserId);
                cmd.Parameters.AddWithValue("@FullName", user.UserdetailsModel.FullName);
                cmd.Parameters.AddWithValue("@Age", user.UserdetailsModel.Age);
                cmd.Parameters.AddWithValue("@Email", user.UserdetailsModel.Email);
                cmd.Parameters.AddWithValue("@Phone", user.UserdetailsModel.Phone);
                cmd.Parameters.AddWithValue("@AlternatePhone", user.UserdetailsModel.AlternatePhone ?? "");
                cmd.Parameters.AddWithValue("@ProfileImage", user.UserdetailsModel.ProfileImage ?? "");
                cmd.Parameters.AddWithValue("@GroupId", user.UserdetailsModel.GroupId);

                cmd.Parameters.AddWithValue("@AddressLine1", user.Address.AddressLine1);
                cmd.Parameters.AddWithValue("@AddressLine2", user.Address.AddressLine2 ?? "");
                cmd.Parameters.AddWithValue("@City", user.Address.City);
                cmd.Parameters.AddWithValue("@State", user.Address.State);
                cmd.Parameters.AddWithValue("@PostalCode", user.Address.PostalCode);
                cmd.Parameters.AddWithValue("@Country", user.Address.Country ?? "India");
                cmd.Parameters.AddWithValue("@AddressType", user.Address.AddressType ?? "Home");
                cmd.Parameters.AddWithValue("@IsPrimary", user.Address.IsPrimary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }

        [HttpDelete]
        [Route("deleteusers/{id}")]
        public IActionResult DeleteUser(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DeleteUserWithAddress", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return Ok();
        }

        //[HttpPost]
        //[Route("searchusers")]
        //public IActionResult SearchUsers(string searchTerm)
        //{
        //    List<Registeruserview> objusers = new List<Registeruserview>();

        //    using (SqlConnection con = new SqlConnection(connectionString))
        //    using (SqlCommand cmd = new SqlCommand("SearchUsers", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);

        //        con.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            UserDetails objuserdetails = new UserDetails
        //            {
        //                UserId = Convert.ToInt32(reader["UserId"]),
        //                FullName = reader["FullName"].ToString(),
        //                Age = Convert.ToInt32(reader["Age"]),
        //                Email = reader["Email"].ToString(),
        //                Phone = reader["Phone"].ToString(),
        //                AlternatePhone = reader["AlternatePhone"].ToString(),
        //                ProfileImage = reader["ProfileImage"].ToString()
        //            };

        //            UserAddress objuserAddress = new UserAddress
        //            {
        //                AddressLine1 = reader["AddressLine1"].ToString(),
        //                AddressLine2 = reader["AddressLine2"].ToString(),
        //                City = reader["City"].ToString(),
        //                State = reader["State"].ToString(),
        //                PostalCode = Convert.ToInt32(reader["PostalCode"]),
        //                Country = reader["Country"].ToString(),
        //                AddressType = reader["AddressType"].ToString(),
        //                IsPrimary = Convert.ToBoolean(reader["IsPrimary"])
        //            };
        //            objusers.Add(new Registeruserview
        //            {
        //                UserdetailsModel = objuserdetails,
        //                Address = objuserAddress
        //            });
        //        }
        //        con.Close();
        //    }

        //    return Ok(objusers);
        //}
        [HttpPost]
        [Route("searchusers")]
        public IActionResult SearchUsers(Searchcriteria objsearchinput)
        {
            List<Registeruserview> objusers = new List<Registeruserview>();

           

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SearchUsersinputs", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@FullName", objSearchcriteria.FullName);
                //cmd.Parameters.AddWithValue("@Email", objSearchcriteria.Email);
                //cmd.Parameters.AddWithValue("@Phone", objSearchcriteria.Phone);
                //cmd.Parameters.AddWithValue("@GroupId", objSearchcriteria.GroupId);

                cmd.Parameters.AddWithValue("@FullName", objsearchinput.FullName?? "");
                cmd.Parameters.AddWithValue("@Email", objsearchinput.Email?? "");
                cmd.Parameters.AddWithValue("@Phone", objsearchinput.Phone ?? "");
                cmd.Parameters.AddWithValue("@GroupId", objsearchinput.GroupId );

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    UserDetails objuserdetails = new UserDetails
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        FullName = reader["FullName"].ToString(),
                        Age = Convert.ToInt32(reader["Age"]),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        AlternatePhone = reader["AlternatePhone"].ToString(),
                        ProfileImage = reader["ProfileImage"].ToString()
                    };

                    UserAddress objuserAddress = new UserAddress
                    {
                        AddressLine1 = reader["AddressLine1"].ToString(),
                        AddressLine2 = reader["AddressLine2"].ToString(),
                        City = reader["City"].ToString(),
                        State = reader["State"].ToString(),
                        PostalCode = Convert.ToInt32(reader["PostalCode"]),
                        Country = reader["Country"].ToString(),
                        AddressType = reader["AddressType"].ToString(),
                        IsPrimary = Convert.ToBoolean(reader["IsPrimary"])
                    };
                    objusers.Add(new Registeruserview
                    {
                        UserdetailsModel = objuserdetails,
                        Address = objuserAddress
                    });
                }
                con.Close();
            }

            return Ok(objusers);
        }
        [HttpPost]
        [Route("paginatedusers")]
        public IActionResult GetPaginatedUsers(PaginationRequest request)
        {
            List<Registeruserview> objregisteruserviews = new List<Registeruserview>();
            int totalCount = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllUsersWithAddresspagination", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Page", request.Page);
                cmd.Parameters.AddWithValue("@PageSize", request.PageSize);
                cmd.Parameters.AddWithValue("@SortBy", request.SortBy ?? "FullName");
                cmd.Parameters.AddWithValue("@SortDirection", request.IsAsc ? "ASC" : "DESC");

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        UserDetails objuserdetails = new UserDetails
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            FullName = reader["FullName"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),
                            Email = reader["Email"].ToString(),
                            GroupId = Convert.ToInt32(reader["GroupId"]),
                            Phone = reader["Phone"].ToString(),
                            AlternatePhone = reader["AlternatePhone"].ToString()
                        };

                        UserAddress objaddress = new UserAddress
                        {
                            AddressLine1 = reader["AddressLine1"].ToString(),
                            AddressLine2 = reader["AddressLine2"].ToString(),
                            City = reader["City"].ToString(),
                            
                            PostalCode = Convert.ToInt32(reader["PostalCode"]),
                            
                            AddressType = reader["AddressType"].ToString(),
                           
                        };

                        objregisteruserviews.Add(new Registeruserview { UserdetailsModel = objuserdetails, Address = objaddress });
                    }
                   
                    if (reader.NextResult() && reader.Read())
                    {
                        totalCount = Convert.ToInt32(reader["TotalCount"]);
                    }
                    con.Close();
                }


                //objregisteruserviews = request.SortBy switch
                //{
                //    "Email" => request.IsAsc ? objregisteruserviews.OrderBy(x => x.UserdetailsModel.Email).ToList() : objregisteruserviews.OrderByDescending(x => x.UserdetailsModel.Email).ToList(),
                //    "Phone" => request.IsAsc ? objregisteruserviews.OrderBy(x => x.UserdetailsModel.Phone).ToList() : objregisteruserviews.OrderByDescending(x => x.UserdetailsModel.Phone).ToList(),
                //    _ => request.IsAsc ? objregisteruserviews.OrderBy(x => x.UserdetailsModel.FullName).ToList() : objregisteruserviews.OrderByDescending(x => x.UserdetailsModel.FullName).ToList()
                //};

               
            }
            //var totalCount = objregisteruserviews.Count;
            //var pagedUsers = objregisteruserviews.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();

            var response = new PaginatedResponse
            {
                Users = objregisteruserviews,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                CurrentPage = request.Page,
                Totalcount = totalCount
            };

            return Ok(response);
        }
        [HttpPost]
        [Route("savegrouproles")]
        public async Task<IActionResult> SaveGroupRoles(Grouproleapimodel apimodel)
        {
           
                // Convert selected roles to comma-separated string
                string roleIdsCsv = apimodel.SelectedRoleIds != null
                    ? string.Join(",", apimodel.SelectedRoleIds)
                    : "";

               
               
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveGroupRoles", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@GroupId", apimodel.GroupId);
                        cmd.Parameters.AddWithValue("@SelectedRoleIds", roleIdsCsv);

                        con.Open();
                        await cmd.ExecuteNonQueryAsync();
                        con.Close();
                    }
                }

                return Json(new { success = true });
            
           
        }


    }
}


   

