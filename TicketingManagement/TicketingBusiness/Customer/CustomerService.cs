using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data.Entity;
using TicketingData.Context;
using TicketingData.CustomerRepository;
using TicketingData.EntityModel.Customer;
using TicketingModel.Customer;

namespace TicketingBusiness.CustomerService
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public CustomerService(
            ICustomerRepository customerRepository,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
            _context = context;
        }

        public async Task<(List<CustomerViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _customerRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<CustomerViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _customerRepository.GetByIdAsync(id);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _customerRepository.GetByEmailAsync(email);
        }

        public async Task AddAsync(Customer customer)
        {
            await _customerRepository.AddAsync(customer);
        }

        public async Task UpdateAsync(Customer customer)
        {
            await _customerRepository.UpdateAsync(customer);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _customerRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string email, int id)
        {
            return await _customerRepository.ExistsAsync(email, id);
        }


        // ================= Customer + Child Mapping =================
        public async Task<int> CreateCustomerAsync(CustomerViewModel model)
        {
            var customer = _mapper.Map<Customer>(model);
            customer.CreatedOn = DateTime.Now;

            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();

            // Branch mapping
            if (model.createBranch != null && model.createBranch.Any())
            {
                var branchEntities = model.createBranch.Select(x => new CustomerBranch
                {
                    CustomerId = customer.Id,
                    BranchId = x.BranchList.Id ?? 0,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 1
                }).ToList();

                await _context.CustomerBranch.AddRangeAsync(branchEntities);
            }

            // Salesman mapping
            if (model.createUserSalesMen != null && model.createUserSalesMen.Any())
            {
                var salesmenEntities = model.createUserSalesMen.Select(x => new CustomerSalesPerson
                {
                    CustomerId = customer.Id,
                    SalesmanId = x.SalesmanList.Id ?? 0,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 1
                }).ToList();

                await _context.CustomerSalesPerson.AddRangeAsync(salesmenEntities);
            }

            // Service Engineer mapping
            if (model.ServiceEngineers != null && model.ServiceEngineers.Any())
            {
                var serviceEntities = model.ServiceEngineers.Select(x => new CustomerServiceEngineer
                {
                    ServiceEngineerId = x.ServiceEnginnerList.Id ?? 0, 
                    CustomerId = customer.Id,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 1
                }).ToList();

                await _context.CustomerServiceEngineer.AddRangeAsync(serviceEntities);
            }

            return await _context.SaveChangesAsync();
        }


        public async Task<int> UpdateCustomerAsync(CustomerViewModel model)
        {


            Customer customer = _context.Customer.FirstOrDefault(x => x.Id == model.Id);


            // Update Customer
            customer.CustomerName = model.CustomerName;
            customer.Mobile = model.Mobile;
            customer.Email = model.Email;
            customer.IsActive = model.IsActive;
            customer.UpdatedOn = DateTime.Now;
            customer.Username = model.Username;
            customer.Passwrod = model.Password;
            customer.ConfirmPassword = model.ConfirmPassword;

           await _customerRepository.UpdateAsync(customer); 

            // branch mapping (SYNC)

            var existingBranch =  _context.CustomerBranch
                .Where(x => x.CustomerId == model.Id)
                .ToList();

            if (existingBranch.Any())
                _context.CustomerBranch.RemoveRange(existingBranch);

            if (model.createBranch != null && model.createBranch.Any())
            {
                var branchEntities = model.createBranch
                    .Where(x => x.BranchList?.Id != null)
                    .Select(x => new CustomerBranch
                    {
                        CustomerId = customer.Id,
                        BranchId = x.BranchList.Id.Value,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = 1
                    })
                    .ToList();

                if (branchEntities.Any())
                     _context.CustomerBranch.AddRange(branchEntities);
            }

            // Salesman mapping (SYNC)

            var existingSalesmen =  _context.CustomerSalesPerson
                .Where(x => x.CustomerId == model.Id)
                .ToList();

            if (existingSalesmen.Any())
                _context.CustomerSalesPerson.RemoveRange(existingSalesmen);

            if (model.createUserSalesMen != null && model.createUserSalesMen.Any())
            {
                var salesmenEntities = model.createUserSalesMen
                    .Where(x => x.SalesmanList?.Id != null)
                    .Select(x => new CustomerSalesPerson
                    {
                        CustomerId = customer.Id,
                        SalesmanId = x.SalesmanList.Id.Value,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = 1
                    })
                    .ToList();

                if (salesmenEntities.Any())
                     _context.CustomerSalesPerson.AddRange(salesmenEntities);
            }

            // Service Engineer mapping (SYNC)

            var existingEngineers =  _context.CustomerServiceEngineer
                .Where(x => x.CustomerId == model.Id)
                .ToList();

            if (existingEngineers.Any())
                _context.CustomerServiceEngineer.RemoveRange(existingEngineers);

            if (model.ServiceEngineers != null && model.ServiceEngineers.Any())
            {
                var serviceEntities = model.ServiceEngineers
                    .Where(x => x.ServiceEnginnerList?.Id != null)
                    .Select(x => new CustomerServiceEngineer
                    {
                        CustomerId = customer.Id,
                        ServiceEngineerId = x.ServiceEnginnerList.Id.Value,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = 1
                    })
                    .ToList();

                if (serviceEntities.Any())
                     _context.CustomerServiceEngineer.AddRange(serviceEntities);
            }

            return  _context.SaveChanges();
        }

        public List<SalesmanAssignViewModel> GetSalesManById(int id)
        {
            return _customerRepository.GetSalesManById(id);
        }

        public List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int id)
        {
            return _customerRepository.GetServiceEnginnerById(id);
        }

        public List<CustomerBranchViewModel> GetCustomerBranchById(int id)
        {
            return _customerRepository.GetCustomerBranchById(id);
        }


    }
}
