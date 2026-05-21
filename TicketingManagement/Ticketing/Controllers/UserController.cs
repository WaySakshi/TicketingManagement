using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using TicketingBusiness.RoleService;
using TicketingBusiness.UserService;
using TicketingModel.UserModel;

namespace Ticketing.Controllers
{
    public class UserController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IRoleService _roleService;

        public UserController(IUserService userService, IMapper mapper, IRoleService roleService, IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _roleService = roleService;
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Index(string? type, int? typeId)
        {
            int? RoleFilterId = null;

            bool isHomeMadeBakers = (_httpContextAccessor.HttpContext?.Request.RouteValues["tenant"]?.ToString()?.ToLower() ?? "") == "homemadebakers"
                                 || (_httpContextAccessor.HttpContext?.Request.RouteValues["tenant"]?.ToString()?.ToLower() ?? "") == "moldmanprecisions";

            if (isHomeMadeBakers)
            {
                if (!string.IsNullOrEmpty(type))
                {
                    var role = await _roleService.GetByNameAsync(type);
                    if (role != null)
                    {
                        RoleFilterId = role.Id;
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(type))
                {
                    type = null;
                }
            }

            //ViewBag.RoleFilterId = RoleFilterId;
            ViewBag.AddButton = string.IsNullOrWhiteSpace(type) ? "User" : type;
            ViewBag.UserTypeId = typeId;

            return View();
        }

        public async Task<IActionResult> GetUserList([DataSourceRequest] DataSourceRequest request, int UserTypeId)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

            //if (UserTypeId > 0)
            //{
            //    filters.Add("UserTypeId", (UserTypeId.ToString(), "="));
            //}


            var (data, totalCount) = await _userService.GetAllAsync(filters, UserTypeId);

            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };

            return Json(result);
        }


        public async Task<IActionResult> _AddOrEdit(int id = 0, string userType = null, int userTypeId = 0)
        {
            UserViewModel model;

            // Gender list from enum
            ViewBag.GenderList = Enum.GetValues(typeof(Gender))
                                     .Cast<Gender>()
                                     .Select(g => new
                                     {
                                         Id = g.ToString(),
                                         Name = g.GetType()
                                                 .GetField(g.ToString())
                                                 .GetCustomAttribute<DisplayAttribute>()?.Name ?? g.ToString()
                                     }).ToList();

            if (id == 0)
            {
                model = new UserViewModel();

                ViewBag.UserType = userType;
                ViewBag.UserTypeId = userTypeId;
                model.IsWhatsAppEnabled = true;
                model.IsActive = true;
                return PartialView("_AddOrEdit", model);
            }

            model = await _userService.GetByIdAsync(id);
            if (model == null)
                return NotFound();

            // SET FROM DB MODEL
            ViewBag.UserTypeId = model.UserTypeId;
            ViewBag.UserType = await _userService.GetUserTypeName((int)model.UserTypeId);
  

            return PartialView("_AddOrEdit", model);
        }



        // Post Method of User Data
        [HttpPost]
        public async Task<IActionResult> _AddOrEdit(UserViewModel user)
        {

            List<CustomerBranchViewModel> branchList = new();
            if (!string.IsNullOrEmpty(user.BranchGridJson))
            {
                branchList = JsonConvert
                    .DeserializeObject<List<CustomerBranchViewModel>>(user.BranchGridJson)
                    ?? new List<CustomerBranchViewModel>();
            }

            List<SalesmanAssignViewModel> salesmanList = new();

            if (!string.IsNullOrEmpty(user.SalesmanGridJson))
            {
                salesmanList = JsonConvert
                    .DeserializeObject<List<SalesmanAssignViewModel>>(user.SalesmanGridJson)
                    ?? new List<SalesmanAssignViewModel>();
            }
            List<ServiceEngineerAssignViewModel> servieEngineerList = new();

            if (!string.IsNullOrEmpty(user.ServiceEnginnerGridJson))
            {
                servieEngineerList = JsonConvert
                    .DeserializeObject<List<ServiceEngineerAssignViewModel>>(user.ServiceEnginnerGridJson)
                    ?? new List<ServiceEngineerAssignViewModel>();
            }

            List<UserAssignViewModel> assignUserList = new();

            if (!string.IsNullOrEmpty(user.AssignUserGridJson))
            {
                assignUserList = JsonConvert
                    .DeserializeObject<List<UserAssignViewModel>>(user.AssignUserGridJson)
                    ?? new List<UserAssignViewModel>();
            }

            if (user.Id == 0)
            {
                user.UserName = string.IsNullOrEmpty(user.UserName) ? "" : user.UserName;
                user.Password = string.IsNullOrEmpty(user.Password) ? "" : user.Password;
                user.ConfirmPassword = string.IsNullOrEmpty(user.ConfirmPassword) ? "" : user.ConfirmPassword;
                if (user.RoleId == 0 || user.RoleId == null)
                {
                    user.RoleId = 1;
                }
                user.createUserSalesMen = salesmanList;
                user.ServiceEngineers = servieEngineerList;
                user.AssignUsers = assignUserList;
                user.createBranch = branchList;

                var result = await _userService.CreateAsync(user);

                if (result == -1)
                    return Json(new { success = false, field = "UserName", message = "Username already exists." });

                if (result == -2)
                    return Json(new { success = false, field = "Email", message = "Email already exists." });

                if (result == -3)
                    return Json(new { success = false, field = "PhoneNumber", message = "Phone number already exists." });

                if (result > 0)
                    return Json(new { success = true , message = "Saved Successfully!" });
            }
            else
            {
                var existing = await _userService.GetByIdAsync(user.Id);
                if (existing == null)
                    return NotFound();
                user.UserName = string.IsNullOrEmpty(user.UserName) ? "" : user.UserName;
                user.Password = string.IsNullOrEmpty(user.Password) ? "" : user.Password;

                user.ConfirmPassword = string.IsNullOrEmpty(user.ConfirmPassword) ? "" : user.ConfirmPassword;
                user.createUserSalesMen = salesmanList;
                user.ServiceEngineers = servieEngineerList;
                user.createBranch = branchList;
                user.AssignUsers = assignUserList;
                var result = await _userService.UpdateAsync(user);

                if (result == -1)
                    return Json(new { success = false, field = "UserName", message = "Username already exists." });

                if (result == -2)
                    return Json(new { success = false, field = "Email", message = "Email already exists." });

                if (result == -3)
                    return Json(new { success = false, field = "PhoneNumber", message = "Phone number already exists." });


                if (result > 0)
                    return Json(new { success = true , message = "Update Successfully!" });
            }

            return Json(new { success = false, message = "Something went wrong." });
        }


        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _userService.DeleteAsync(id);
            return Json(new { success = true, message = "deleted successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUserForAssign()
        {
            int userId = CurrentUserId;
            string username = CurrentUserName;
            var data = await _userService.GetAllUserForAssign(CurrentUserId);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesmanUsers()
        {
            var data = await _userService.GetSalesmanUsersAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceEngineerUser()
        {
            var data = await _userService.GetServiceEngineerUserAsync();
            return Json(data);
        }

        public async Task<IActionResult> GetSalesManById([DataSourceRequest] DataSourceRequest request, int Id)
        {
            try
            {
                List<SalesmanAssignViewModel> CADItems = _userService.GetSalesManById(Id);
                DataSourceResult result = CADItems.ToDataSourceResult(request, p => new SalesmanAssignViewModel
                {
                    Id = p.Id,
                    SalesmanList = p.SalesmanList,
                    Email = p.Email,
                    Mobile = p.Mobile,
                    SalesmanName = p.SalesmanName
                });
                return Json(result);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetServiceEnginnerById([DataSourceRequest] DataSourceRequest request, int Id)
        {
            try
            {
                List<ServiceEngineerAssignViewModel> CADItems = _userService.GetServiceEnginnerById(Id);
                DataSourceResult result = CADItems.ToDataSourceResult(request, p => new ServiceEngineerAssignViewModel
                {
                    Id = p.Id,
                    ServiceEnginnerList = p.ServiceEnginnerList,
                    Email = p.Email,
                    Mobile = p.Mobile,
                    SalesmanName = p.SalesmanName


                });
                return Json(result);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetAllAssignUserById([DataSourceRequest] DataSourceRequest request, int Id)
        {
            try
            {
                List<UserAssignViewModel> CADItems = _userService.GetAllAssignUserById(Id);
                DataSourceResult result = CADItems.ToDataSourceResult(request, p => new UserAssignViewModel
                {
                    Id = p.Id,
                    UserAssignList = p.UserAssignList,
                    Email = p.Email,
                    Mobile = p.Mobile,
                    RoleName = p.RoleName


                });
                return Json(result);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetCustomerBranchById([DataSourceRequest] DataSourceRequest request, int Id)
        {
            try
            {
                List<CustomerBranchViewModel> CADItems = _userService.GetCustomerBranchById(Id);
                DataSourceResult result = CADItems.ToDataSourceResult(request, p => new CustomerBranchViewModel
                {
                    Id = p.Id,
                    BranchList = p.BranchList,
                    Email = p.Email,
                    Mobile = p.Mobile,
                    BranchName = p.BranchName,
                    Address = p.Address,
                    ContactPerson = p.ContactPerson,


                });
                return Json(result);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetCustomersDropdown([DataSourceRequest] DataSourceRequest request)
        {
            Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

            filters["IsActive"] = ("true", "=");

            var userDetails =await _userService.GetByIdAsync(CurrentUserId);
            int usertypeid = userDetails.UserTypeId ?? 0;

            var (data, totalCount) = await _userService.GetAllCustomerAsync(filters , usertypeid);

            var result = new DataSourceResult
            {
                Data = data,
                Total = totalCount
            };

            return Json(result);
        }

        // it will fetch the customer details
        [HttpGet]
        public async Task<IActionResult> GetCustomerDetailsById(int customerId)
        {
            try
            {
                var entity = await _userService.GetByIdAsync(customerId);
                return Json(entity);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IActionResult> IsEmailExists(string Email, int Id)
        {
            return Json(!await _userService.IsEmailTakenAsync(Email, Id));
        }
        public async Task<IActionResult> IsPhoneNumberExists(string PhoneNumber, int Id)
        {
            return Json(!await _userService.IsPhoneNumberTakenAsync(PhoneNumber, Id));
        }
        public async Task<IActionResult> IsUserNameExists(string UserName, int Id)
        {
            return Json(!await _userService.IsUserNameTakenAsync(UserName, Id));
        }


    }
}
