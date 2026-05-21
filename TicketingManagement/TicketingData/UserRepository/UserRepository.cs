using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Customer;
using TicketingData.Filters;
using TicketingModel.UserModel;

namespace TicketingData.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(List<User>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters,int UserTypeId)
        {
            var query = _context.User
                .Where(e => e.IsDeleted == null  && e.UserTypeId == UserTypeId).AsNoTracking();
            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);
            var data = await query.ToListAsync();
            return (data, totalCount);

        }

        public async Task<string> GetUserTypeName(int id)
        {
            return await _context.UserType
                .Where(y => y.Id == id)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();
        }


        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.User.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == null);
        }
        public async Task<List<User>> GetUserTypeByIdAsync(int id)
        {
            return await _context.User.Where(x => x.UserTypeId == id && x.IsDeleted == null && x.IsActive == true).ToListAsync();
        }

        public async Task<string?> GetEmailByRoleAsync(string roleName)
        {
            return await (
                from u in _context.User
                join r in _context.Role on u.RoleId equals r.Id
                where r.RoleName == roleName
                      && u.IsDeleted == null
                select u.Email
            ).FirstOrDefaultAsync();
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            return await _context.User
                .FirstOrDefaultAsync(x => x.UserName == userName);
        }

        public async Task AddAsync(User entity)
        {
            await _context.User.AddAsync(entity);
        }

        public void Update(User entity)
        {
            _context.User.Update(entity);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<List<UserAssignDropdownDto>> GetAllUserForAssignAsync(int userId)
        {
            return await (
                from u in _context.User
                join r in _context.Designation
                    on u.DesignationId equals r.Id into designationGroup
                from r in designationGroup.DefaultIfEmpty()   // LEFT JOIN
                where u.Id != userId
                      && u.UserTypeId == 5
                      && u.IsDeleted == null
                select new UserAssignDropdownDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Mobile = u.PhoneNumber,
                    RoleName = r != null ? r.Name : null
                }
            ).ToListAsync();
        }


        public async Task<List<SalesmanDropdownDto>> GetSalesmanUsersAsync()
        {
            return await _context.User
                .Where(x => x.UserTypeId == 4 && x.IsDeleted == null)
                .Select(x => new SalesmanDropdownDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Mobile = x.PhoneNumber
                })
                .ToListAsync();
        }

        public async Task<List<ServiceEngineerDpDto>> GetServiceEngineerUserAsync()
        {
            return await _context.User
                .Where(x => x.UserTypeId == 3 && x.IsDeleted == null)
                .Select(x => new ServiceEngineerDpDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Mobile = x.PhoneNumber
                })
                .ToListAsync();
        }

        public List<SalesmanAssignViewModel> GetSalesManById(int userId)
        {
            return (
                from csp in _context.CustomerSalesPerson

                join u in _context.User
                    on csp.CustomerId equals u.Id   // Salesman

                join c in _context.User
                    on csp.SalesmanId equals c.Id into customerJoin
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

        public List<UserAssignViewModel> GetAllAssignUserById(int userId)
        {
            return (
                from ua in _context.UserAssignmet

                    // Child User (Salesman)
                join u in _context.User
                    on ua.ChildUserId equals u.Id

                // LEFT JOIN Designation
                join r in _context.Designation
                    on u.DesignationId equals r.Id into designationGroup
                from r in designationGroup.DefaultIfEmpty()

                where ua.ParentUserId == userId
                      && ua.IsDeleted == null
                      && ua.IsActive == true

                select new UserAssignViewModel
                {
                    Id = ua.Id,   // UserAssignment table Id

                    UserAssignList = new UserAssignDropdownDto
                    {
                        Id = u.Id,
                        Name = u.Name
                    },

                    Name = u.Name,
                    Email = u.Email,
                    Mobile = u.PhoneNumber,
                    RoleName = r != null ? r.Name : null
                }
            ).ToList();
        }

        public async Task<List<UserTypeViewModel>> GetAllUserType()
        {
            return await _context.UserType.Select(x => new UserTypeViewModel
            {
                Id = x.Id,
                Name = x.Name,
            }).ToListAsync();
        }


        public List<CustomerBranchViewModel> GetCustomerBranchById(int custId)
        {
            var result = (
                from csp in _context.CustomerBranch
                join u in _context.Branch
                    on csp.CustomerId equals u.Id
                    into salesmanJoin
                from u in salesmanJoin.DefaultIfEmpty()
                join c in _context.Branch
                    on csp.BranchId equals c.Id
                    into customerJoin
                from c in customerJoin.DefaultIfEmpty()
                where csp.CustomerId == custId  // use parameter!
                      && csp.IsDeleted == null
                      && csp.IsActive == true
                select new CustomerBranchViewModel
                {
                    Id = csp.Id,
                    BranchList = c != null ? new BranchDropdownDto
                    {
                        Id = c.Id,
                        Name = c.Name
                    } : null,
                    BranchName = c != null ? c.Name : null,
                    Email = csp.Email,
                    Address = csp.Address,
                    ContactPerson = csp.ContactPerson,
                }
            ).ToList();
            return result;
        }



        public async Task<(List<User?>, int TotalCount)> GetAllCustomerAsync(Dictionary<string, (string, string)> filters,int usertypeid)
        {
            IQueryable<User> query = _context.User.Where(u => u.IsDeleted == null && u.UserTypeId == 2).AsNoTracking();

            // 🔥 MAIN CONDITION
            if (usertypeid == 4)
            {
                query =
                    from u in query
                    join csp in _context.CustomerSalesPerson
                        on u.Id equals csp.CustomerId
                    where csp.IsDeleted == null
                    select u;
            }

            query = query.OrderByDescending(u => u.CreatedOn);

            query = QueryableExtensions
                .CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);

            var data = await query.ToListAsync();
            return (data, totalCount);
        }


        public async Task<bool> UserNameExistsAsync(string userName, int userId)
        {
            return await _context.User.AnyAsync(u => u.UserName == userName && u.Id != userId && u.IsActive && u.IsDeleted == null);
        }

        public async Task<bool> EmailExistsAsync(string email, int userId)
        {
            return await _context.User.AnyAsync(u => u.Email == email && u.Id != userId && u.IsActive && u.IsDeleted == null);
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber, int userId)
        {
            return await _context.User.AnyAsync(u => u.PhoneNumber == phoneNumber && u.Id != userId && u.IsActive && u.IsDeleted == null);
        }

    }
}
