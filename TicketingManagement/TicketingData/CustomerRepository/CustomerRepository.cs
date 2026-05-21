using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.Customer;
using TicketingData.Filters;
using TicketingModel.Customer;

namespace TicketingData.CustomerRepository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Customer>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var query = _context.Customer
                .Where(c => c.IsDeleted == null)
                .OrderByDescending(c => c.CreatedOn)
                .AsNoTracking();

            query = QueryableExtensions
                .CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customer.FindAsync(id);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            email = email.Trim().ToLower();

            return await _context.Customer
                .FirstOrDefaultAsync(c =>
                    c.Email.ToLower() == email &&
                    c.IsDeleted == null);
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customer.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var customer = await _context.Customer.FindAsync(id);
            if (customer == null)
                return 0;

            customer.IsDeleted = DateTime.Now;
            _context.Customer.Update(customer);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        public async Task<bool> ExistsAsync(string email, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim().ToLower();

            return await _context.Customer
                .AnyAsync(c =>
                    c.Email != null &&
                    c.Email.ToLower() == email &&
                    c.Id != idToExclude &&
                    c.IsDeleted == null);
        }


        public List<SalesmanAssignViewModel> GetSalesManById(int userId)
        {
            return (
                from csp in _context.CustomerSalesPerson

                join u in _context.User
                    on csp.SalesmanId equals u.Id   // Salesman

                join c in _context.User
                    on csp.CustomerId equals c.Id into customerJoin
                from c in customerJoin.DefaultIfEmpty() // LEFT JOIN

                where csp.CustomerId == userId
                      && csp.IsDeleted == null
                      && csp.IsActive == true

                select new SalesmanAssignViewModel
                {
                    Id = csp.Id, // mapping table id

                    SalesmanList = new SalesmanDropdownDto
                    {
                        Id = c.Id,
                        Name = c.Name
                    },

                    SalesmanName = c.Name,
                    Email = c.Email,
                    Mobile = c.PhoneNumber
                }
            ).ToList();
        }

        public List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int userId)
        {
            return (
                from csp in _context.CustomerServiceEngineer

                join u in _context.User
                    on csp.CustomerId equals u.Id   // Salesman

                join c in _context.User
                    on csp.ServiceEngineerId equals c.Id into customerJoin
                from c in customerJoin.DefaultIfEmpty() // LEFT JOIN

                where csp.CustomerId == userId
                      && csp.IsDeleted == null
                      && csp.IsActive == true

                select new ServiceEngineerAssignViewModel
                {
                    Id = csp.Id, // mapping table id

                    ServiceEnginnerList = new ServiceEngineerDpDto
                    {
                        Id = c.Id,
                        Name = c.Name
                    },

                    SalesmanName = c.Name,
                    Email = c.Email,
                    Mobile = c.PhoneNumber
                }
            ).ToList();
        }

        public List<CustomerBranchViewModel> GetCustomerBranchById(int custId)
        {
            return (
                from csp in _context.CustomerBranch

                join u in _context.Branch
                    on csp.CustomerId equals u.Id   // Salesman

                join c in _context.Branch
                    on csp.BranchId equals c.Id into customerJoin
                from c in customerJoin.DefaultIfEmpty() // LEFT JOIN

                where csp.CustomerId == custId
                      && csp.IsDeleted == null
                      && csp.IsActive == true

                select new CustomerBranchViewModel
                {
                    Id = csp.Id, // mapping table id

                    BranchList = new BranchDropdownDto
                    {
                        Id = c.Id,
                        Name = c.Name
                    },

                    BranchName = c.Name,
                    //Email = c.Email,
                    //Address = c.Address,
                    //ContactPerson = c.ContactPerson,
                }
            ).ToList();
        }
    }
}
