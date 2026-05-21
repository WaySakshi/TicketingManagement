using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TicketingBusiness.CustomerService;
using TicketingData.EntityModel.Customer;
using TicketingModel.Customer;

public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;
    private readonly IMapper _mapper;

    public CustomerController(ICustomerService customerService, IMapper mapper)
    {
        _customerService = customerService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> GetCustomers([DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters =
            FilterBuilder.PrepareFilters(request);

        var (data, totalCount) = await _customerService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> AddOrEdit(int id)
    {
        CustomerViewModel model;

        if (id == 0)
        {
            model = new CustomerViewModel { IsActive = true };
        }
        else
        {
            var entity = await _customerService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<CustomerViewModel>(entity);
        }

        return PartialView("AddOrEdit", model);
    }

    //[HttpPost]
    //public async Task<IActionResult> AddOrEdit(CustomerViewModel model)
    //{
    //    bool isDuplicate =
    //        await _customerService.ExistsAsync(model.Email, model.Id);

    //    if (isDuplicate)
    //    {
    //        return Json(new
    //        {
    //            success = false,
    //            message = "Email already exists."
    //        });
    //    }


    //    List<SalesmanAssignViewModel> salesmanList = new();

    //    if (!string.IsNullOrEmpty(model.SalesmanGridJson))
    //    {
    //        salesmanList = JsonConvert
    //            .DeserializeObject<List<SalesmanAssignViewModel>>(model.SalesmanGridJson)
    //            ?? new List<SalesmanAssignViewModel>();
    //    }
    //    List<ServiceEngineerAssignViewModel> servieEngineerList = new();

    //    if (!string.IsNullOrEmpty(model.ServiceEnginnerGridJson))
    //    {
    //        servieEngineerList = JsonConvert
    //            .DeserializeObject<List<ServiceEngineerAssignViewModel>>(model.ServiceEnginnerGridJson)
    //            ?? new List<ServiceEngineerAssignViewModel>();
    //    }

    //    if (model.Id == 0)
    //    {
    //        // Create
    //        model.createUserSalesMen = salesmanList;
    //        model.ServiceEngineers = servieEngineerList;
    //        var entity = _mapper.Map<Customer>(model);
    //        await _customerService.AddAsync(entity);
    //        model.Id = entity.Id;
    //    }
    //    else
    //    {
    //        // Update
    //        var entity = await _customerService.GetByIdAsync(model.Id);
    //        if (entity == null)
    //            return Json(new
    //            {
    //                success = false,
    //                message = "Customer not found."
    //            });

    //        entity.CustomerName = model.CustomerName;
    //        entity.Mobile = model.Mobile;
    //        entity.Email = model.Email;
    //        entity.IsActive = model.IsActive;
    //        entity.UpdatedOn = DateTime.Now;
    //        await _customerService.UpdateAsync(entity);
    //    }

    //    return Json(new { success = true });
    //}


    [HttpPost]
    public async Task<IActionResult> AddOrEdit(CustomerViewModel model)
    {

        // Check for duplicate Email
        bool isDuplicate = await _customerService.ExistsAsync(model.Email, model.Id);
        if (isDuplicate)
        {
            return Json(new
            {
                success = false,
                message = "Email already exists."
            });
        }
        //  Deserialize Salesman and Service Engineer JSON
        List<CustomerBranchViewModel> branchList = new();
        if (!string.IsNullOrEmpty(model.BranchGridJson))
        {
            branchList = JsonConvert
                .DeserializeObject<List<CustomerBranchViewModel>>(model.BranchGridJson)
                ?? new List<CustomerBranchViewModel>();
        }

        List<SalesmanAssignViewModel> salesmanList = new();
        if (!string.IsNullOrEmpty(model.SalesmanGridJson))
        {
            salesmanList = JsonConvert
                .DeserializeObject<List<SalesmanAssignViewModel>>(model.SalesmanGridJson)
                ?? new List<SalesmanAssignViewModel>();
        }

        List<ServiceEngineerAssignViewModel> serviceEngineerList = new();
        if (!string.IsNullOrEmpty(model.ServiceEnginnerGridJson))
        {
            serviceEngineerList = JsonConvert
                .DeserializeObject<List<ServiceEngineerAssignViewModel>>(model.ServiceEnginnerGridJson)
                ?? new List<ServiceEngineerAssignViewModel>();
        }

        model.createBranch = branchList;
        model.createUserSalesMen = salesmanList;
        model.ServiceEngineers = serviceEngineerList;

        // 3️⃣ Create or Update
        if (model.Id == 0)
        {
            // Create new customer
            model.ConfirmPassword = model.Password;
            var result = await _customerService.CreateCustomerAsync(model);
            if (result > 0)
            {
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Something went wrong while creating the customer." });
        }
        else
        {
            // Update existing customer
            var entity = await _customerService.GetByIdAsync(model.Id);
            if (entity == null)
            {
                return Json(new { success = false, message = "Customer not found." });
            }

            var result = await _customerService.UpdateCustomerAsync(model);
            if (result > 0)
            {
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Something went wrong while updating the customer." });
        }
    }


    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _customerService.DeleteAsync(id);

        if (result == -1)
            return Json(new
            {
                success = false,
                message = "Customer is used. Cannot delete."
            });

        if (result == 0)
            return Json(new
            {
                success = false,
                message = "Customer not found."
            });

        if (result == 1)
            return Json(new
            {
                success = true,
                message = "Deleted successfully."
            });

        return Json(new
        {
            success = false,
            message = "Something went wrong."
        });
    }

    public async Task<IActionResult> GetCustomersDropdown(
        [DataSourceRequest] DataSourceRequest request)
    {
        Dictionary<string, (string, string)> filters =
            FilterBuilder.PrepareFilters(request);

        filters["IsActive"] = ("true", "=");

        var (data, totalCount) = await _customerService.GetAllAsync(filters);

        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };

        return Json(result);
    }


    public async Task<IActionResult> GetSalesManById([DataSourceRequest] DataSourceRequest request, int Id)
    {
        try
        {
            List<SalesmanAssignViewModel> CADItems = _customerService.GetSalesManById(Id);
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
            List<ServiceEngineerAssignViewModel> CADItems = _customerService.GetServiceEnginnerById(Id);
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

    public async Task<IActionResult> GetCustomerBranchById([DataSourceRequest] DataSourceRequest request, int Id)
    {
        try
        {
            List<CustomerBranchViewModel> CADItems = _customerService.GetCustomerBranchById(Id);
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


    // it will fetch the customer details
    [HttpGet]
    public async Task<IActionResult> GetCustomerDetailsById(int customerId)
    {
        try
        {
            var entity = await _customerService.GetByIdAsync(customerId);
            return Json(entity);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
