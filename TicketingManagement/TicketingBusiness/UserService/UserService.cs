using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Customer;
using TicketingData.UserRepository;
using TicketingModel.UserModel;

namespace TicketingBusiness.UserService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public UserService(IUserRepository repo, IPasswordHasher<User> passwordHasher, IConfiguration configuration, IMapper mapper, ApplicationDbContext context)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _mapper = mapper;
            _context = context;
        }
        public async Task<(List<UserViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, int UserTypeId)
        {
            var (data, totalCount) = await _repo.GetAllAsync(filters, UserTypeId);

            var result = _mapper.Map<List<UserViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<string> GetUserTypeName(int id)
        {
            return await _repo.GetUserTypeName(id);
        }

        //  GET USER BY ID
        public async Task<UserViewModel> GetByIdAsync(int id)
        {
            var u = await _repo.GetByIdAsync(id);
            if (u == null)
                throw new Exception("User not found");

             List<int> departmentIds = await _context.UserDepartment
                            .Where(x => x.UserId == id)
                            .Select(x => x.DepartmentId)
                            .ToListAsync();

            return new UserViewModel
            {
                Id = u.Id,
                Name = u.Name,
                PhoneNumber = u.PhoneNumber,
                Email = u.Email,
                UserName = u.UserName,
                IsActive = u.IsActive,
                Password = u.Password,
                ConfirmPassword = u.ConfirmPassword,
                IsWhatsAppEnabled = u.IsWhatsAppEnabled,
                DesignationId = u.DesignationId,
                DepartmentId = u.DepartmentId,
                BranchId = u.BranchId,
                CompanyId = u.CompanyId,
                UserTypeId = u.UserTypeId,
                ComplaintTypeId = u.ComplaintTypeId,
                RoleId = u.RoleId,
                DeviceId = u.DeviceId,
                DeviceToken = u.DeviceToken,
                DepartmentIds = departmentIds,
                Gender = u.Gender,
                AlternateNumber = u.AlternateNumber,
                ConcernPerson = u.ConcernPerson,
                Relationship = u.Relationship
                
                //WorkStation = u.WorkStation,
            };
        }

        //  GET USER BY ID
        public async Task<List<UserViewModel>> GetUserTypeByIdAsync(int id)
        {
            var users = await _repo.GetUserTypeByIdAsync(id);
            if (users == null)
                throw new Exception("User not found");

            return users.Select(u => new UserViewModel
            {
                Id = u.Id,
                Name = u.Name,
                PhoneNumber = u.PhoneNumber,
                Email = u.Email,
                UserName = u.UserName,
                IsActive = u.IsActive,
                Password = u.Password,
                ConfirmPassword = u.ConfirmPassword,
                IsWhatsAppEnabled = u.IsWhatsAppEnabled,
                DesignationId = u.DesignationId,
                DepartmentId = u.DepartmentId,
                BranchId = u.BranchId,
                CompanyId = u.CompanyId,
                UserTypeId = u.UserTypeId,
                RoleId = u.RoleId,
                // WorkStation = u.WorkStation
            }).ToList();
        }
        public async Task<int> CreateAsync(UserViewModel model)
        {
            model.UserName = model.UserName?.Trim();
            model.Email = model.Email?.Trim();
            model.PhoneNumber = model.PhoneNumber?.Trim();

            // Check Username
            if (!string.IsNullOrWhiteSpace(model.UserName))
            {
                bool usernameExists = await _context.User
                    .AnyAsync(x => x.UserName == model.UserName && x.IsDeleted == null);

                if (usernameExists)
                    return -1;
            }

            // Check Email
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                bool emailExists = await _context.User
                    .AnyAsync(x => x.Email == model.Email && x.IsDeleted == null);

                if (emailExists)
                    return -2;
            }

            // Check Phone
            if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                bool phoneExists = await _context.User
                    .AnyAsync(x => x.PhoneNumber == model.PhoneNumber && x.IsDeleted == null);

                if (phoneExists)
                    return -3;
            }


            var user = new User
            {
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                UserName = model.UserName,
                Password = model.Password,
                ConfirmPassword = model.ConfirmPassword,
                IsActive = model.IsActive,
                WorkStation = model.WorkStation,
                IsWhatsAppEnabled = model.IsWhatsAppEnabled,
                DesignationId = model.DesignationId,
                DepartmentId = model.DepartmentId,
                CompanyId = model.CompanyId,
                BranchId = model.BranchId,
                UserTypeId = (int)model.UserTypeId,
                CreatedBy = model.CreatedBy,
                ComplaintTypeId = model.ComplaintTypeId,
                CreatedOn = DateTime.Now,
                RoleId = model.RoleId,
                AlternateNumber = model.AlternateNumber,
                Gender = model.Gender,
                ConcernPerson = model.ConcernPerson,
                Relationship = model.Relationship
            };

            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();


            if (model.DepartmentIds != null && model.DepartmentIds.Any())
            {
                var departmentEntities = model.DepartmentIds
                    .Select(deptId => new UserDepartment
                    {
                        UserId = user.Id,
                        DepartmentId = deptId,
                        CreatedOn = DateTime.Now
                    }).ToList();

                await _context.UserDepartment.AddRangeAsync(departmentEntities);
                await _context.SaveChangesAsync();
            }

            // Branch mapping
            if (model.createBranch != null && model.createBranch.Any())
            {
                var branchEntities = model.createBranch.Select(x => new CustomerBranch
                {
                    CustomerId = user.Id,
                    BranchId = x.BranchList.Id ?? 0,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                    CreatedBy = model.CreatedBy,
                    ContactPerson = x.ContactPerson,
                    Email = x.Email,
                    Address = x.Address,
                }).ToList();

                await _context.CustomerBranch.AddRangeAsync(branchEntities);
                await _context.SaveChangesAsync();
            }

            // Assign User Mapping
            if (model.AssignUsers != null && model.AssignUsers.Any())
            {
                var userAssignEntities = model.AssignUsers.Select(x =>
                    new UserAssignmet
                    {
                        ChildUserId = (int)x.UserAssignList.Id,
                        ParentUserId = user.Id,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                    }).ToList();

                await _context.UserAssignmet.AddRangeAsync(userAssignEntities);
                await _context.SaveChangesAsync();
            }

            // Salesman Mapping
            if (model.createUserSalesMen != null && model.createUserSalesMen.Any())
            {
                var salesmanEntities = model.createUserSalesMen.Select(x =>
                    new CustomerSalesPerson
                    {
                        SalesmanId = (int)x.SalesmanList.Id,
                        CustomerId = user.Id,
                        IsActive = true,
                        CreatedBy = model.CreatedBy,
                        CreatedOn = DateTime.Now
                    }).ToList();

                await _context.CustomerSalesPerson.AddRangeAsync(salesmanEntities);
                await _context.SaveChangesAsync();
            }

            // Service Enginner Mapping
            if (model.ServiceEngineers != null && model.ServiceEngineers.Any())
            {
                var serviceEngineerEntities = model.ServiceEngineers.Select(x =>
                    new CustomerServiceEngineer
                    {
                        ServiceEngineerId = (int)x.ServiceEnginnerList.Id,
                        CustomerId = user.Id,
                        IsActive = true,
                        CreatedBy = model.CreatedBy,
                        CreatedOn = DateTime.Now
                    }).ToList();

                await _context.CustomerServiceEngineer.AddRangeAsync(serviceEngineerEntities);
                await _context.SaveChangesAsync();
            }

            return user.Id;
        }

        public async Task<int> UpdateAsync(UserViewModel model)
        {

            if (!string.IsNullOrWhiteSpace(model.UserName))
            {
                bool usernameExists = await _context.User
                    .AnyAsync(x => x.UserName == model.UserName && x.Id != model.Id && x.IsDeleted == null);

                if (usernameExists)
                    return -1;
            }

            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                bool emailExists = await _context.User
                    .AnyAsync(x => x.Email == model.Email && x.Id != model.Id && x.IsDeleted == null);

                if (emailExists)
                    return -2;
            }

            // Check Phone duplicate
            if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                bool phoneExists = await _context.User
                    .AnyAsync(x => x.PhoneNumber == model.PhoneNumber && x.Id != model.Id && x.IsDeleted == null);

                if (phoneExists)
                    return -3; // Phone exists
            }


            var user = await _repo.GetByIdAsync(model.Id);
            if (user == null)
                throw new Exception("User not found");

            user.Name = model.Name;
            user.PhoneNumber = model.PhoneNumber;
            user.Email = model.Email;
            user.UserName = model.UserName;
            user.IsActive = model.IsActive;
            user.WorkStation = model.WorkStation;
            user.UpdatedBy = model.UpdatedBy ?? model.CreatedBy;
            user.UpdatedOn = DateTime.Now;
            user.RoleId = model.RoleId;
            user.Password = model.Password;
            user.ConfirmPassword = model.ConfirmPassword;
            user.DesignationId = model.DesignationId;
            user.DepartmentId = model.DepartmentId;
            user.BranchId = model.BranchId;
            user.CompanyId = model.CompanyId;
            user.IsWhatsAppEnabled = model.IsWhatsAppEnabled;
            user.ComplaintTypeId = model.ComplaintTypeId;
            user.AlternateNumber = model.AlternateNumber;
            user.Gender = model.Gender;
            user.ConcernPerson = model.ConcernPerson;
            user.Relationship = model.Relationship;
            _repo.Update(user);


            // === Department Sync Logic ===
            var existingDepartments = await _context.UserDepartment
                .Where(x => x.UserId == model.Id)
                .ToListAsync();

            if (existingDepartments.Any())
            {
                _context.UserDepartment.RemoveRange(existingDepartments);
            }

            if (model.DepartmentIds != null && model.DepartmentIds.Any())
            {
                var newDepartments = model.DepartmentIds
                    .Select(deptId => new UserDepartment
                    {
                        UserId = model.Id,
                        DepartmentId = deptId,
                        CreatedOn = DateTime.Now
                    }).ToList();

                await _context.UserDepartment.AddRangeAsync(newDepartments);
            }


            // === Customer Branch Assign Sync Logic ===

            var existingBranch = _context.CustomerBranch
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
                        CustomerId = user.Id,
                        BranchId = x.BranchList.Id.Value,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = model.Id,
                        Email = x.Email,
                        ContactPerson = x.ContactPerson,
                        Address = x.Address,
                    })
                    .ToList();

                if (branchEntities.Any())
                    _context.CustomerBranch.AddRange(branchEntities);
            }
            // === User Assign Sync Logic ===
            if (model.AssignUsers != null && model.AssignUsers.Any())
            {

                var existingAssignUser = await _context.UserAssignmet
                    .Where(csp => csp.ParentUserId == model.Id)
                    .ToListAsync();

                if (existingAssignUser.Any())
                {
                    _context.UserAssignmet.RemoveRange(existingAssignUser);
                }


                var newAssignUserEntities = model.AssignUsers.Select(x => new UserAssignmet
                {
                    ChildUserId = (int)x.UserAssignList.Id,
                    ParentUserId = user.Id,
                    IsActive = true,
                    CreatedOn = DateTime.Now,
                }).ToList();

                await _context.UserAssignmet.AddRangeAsync(newAssignUserEntities);
            }
            else
            {
                var allExisting = await _context.UserAssignmet
                    .Where(csp => csp.ParentUserId == model.Id)
                    .ToListAsync();

                if (allExisting.Any())
                {
                    _context.UserAssignmet.RemoveRange(allExisting);
                }
            }

            // === Salesmen Sync Logic ===
            if (model.createUserSalesMen != null && model.createUserSalesMen.Any())
            {
                // 1. Purane saare CustomerSalesPerson records delete karo jo is UserId ke hain
                var existingSalesmen = await _context.CustomerSalesPerson
                    .Where(csp => csp.CustomerId == model.Id)
                    .ToListAsync();

                if (existingSalesmen.Any())
                {
                    _context.CustomerSalesPerson.RemoveRange(existingSalesmen);
                }

                // 2. Naye salesmen insert karo
                var newSalesmanEntities = model.createUserSalesMen.Select(x => new CustomerSalesPerson
                {
                    SalesmanId = (int)x.SalesmanList.Id,
                    CustomerId = user.Id,
                    IsActive = true,
                    CreatedBy = model.UpdatedBy ?? model.CreatedBy,
                    CreatedOn = DateTime.Now
                }).ToList();

                await _context.CustomerSalesPerson.AddRangeAsync(newSalesmanEntities);
            }
            else
            {
                // Agar model mein koi salesman nahi bheja gaya to saare purane delete kar do
                var allExisting = await _context.CustomerSalesPerson
                    .Where(csp => csp.CustomerId == model.Id)
                    .ToListAsync();

                if (allExisting.Any())
                {
                    _context.CustomerSalesPerson.RemoveRange(allExisting);
                }
            }

            // === Service Engineer Sync Logic ===
            if (model.ServiceEngineers != null && model.ServiceEngineers.Any())
            {

                var existingEngineers = await _context.CustomerServiceEngineer
                    .Where(cse => cse.CustomerId == model.Id)
                    .ToListAsync();

                if (existingEngineers.Any())
                {
                    _context.CustomerServiceEngineer.RemoveRange(existingEngineers);
                }
                var newServiceEngineerEntities = model.ServiceEngineers.Select(x => new CustomerServiceEngineer
                {
                    ServiceEngineerId = (int)x.ServiceEnginnerList.Id,
                    CustomerId = user.Id,
                    IsActive = true,
                    CreatedBy = model.UpdatedBy ?? model.CreatedBy,
                    CreatedOn = DateTime.Now
                }).ToList();

                await _context.CustomerServiceEngineer.AddRangeAsync(newServiceEngineerEntities);
            }
            else
            {
                var allExistingEngineers = await _context.CustomerServiceEngineer
                    .Where(cse => cse.CustomerId == model.Id)
                    .ToListAsync();

                if (allExistingEngineers.Any())
                {
                    _context.CustomerServiceEngineer.RemoveRange(allExistingEngineers);
                }
            }

            return await _repo.SaveChangesAsync();
        }

        // DELETE USER 
        public async Task<int> DeleteAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");

            user.IsDeleted = DateTime.Now;
            _repo.Update(user);
            return await _repo.SaveChangesAsync();
        }

        public async Task<List<UserAssignDropdownDto>> GetAllUserForAssign(int userId)
        {
            return await _repo.GetAllUserForAssignAsync(userId);
        }

        public async Task<List<SalesmanDropdownDto>> GetSalesmanUsersAsync()
        {
            return await _repo.GetSalesmanUsersAsync();
        }

        public async Task<List<ServiceEngineerDpDto>> GetServiceEngineerUserAsync()
        {
            return await _repo.GetServiceEngineerUserAsync();
        }

        public List<SalesmanAssignViewModel> GetSalesManById(int id)
        {
            return _repo.GetSalesManById(id);
        }

        public List<ServiceEngineerAssignViewModel> GetServiceEnginnerById(int id)
        {
            return _repo.GetServiceEnginnerById(id);
        }

        public List<UserAssignViewModel> GetAllAssignUserById(int id)
        {
            return _repo.GetAllAssignUserById(id);
        }

        // Get User By Name
        public async Task<User?> GetUserByUserNameAsync(string userName)
        {
            return await _repo.GetByUserNameAsync(userName);
        }
        public async Task<string?> GetEmailByRoleAsync(string roleName)
        {
            return await _repo.GetEmailByRoleAsync(roleName);
        }
        public async Task<List<UserTypeViewModel>> GetAllUserType()
        {
            return await _repo.GetAllUserType();
        }

        public List<CustomerBranchViewModel> GetCustomerBranchById(int id)
        {
            return _repo.GetCustomerBranchById(id);
        }

        public async Task<(List<UserViewModel>, int TotalCount)> GetAllCustomerAsync(Dictionary<string, (string, string)> filters, int usertypeid)
        {
            var (data, totalCount) = await _repo.GetAllCustomerAsync(filters, usertypeid);

            var result = _mapper.Map<List<UserViewModel>>(data);

            return (result, totalCount);
        }

        public Task<bool> IsUserNameTakenAsync(string userName, int userId) => _repo.UserNameExistsAsync(userName, userId);

        public Task<bool> IsEmailTakenAsync(string email, int userId) => _repo.EmailExistsAsync(email, userId);

        public Task<bool> IsPhoneNumberTakenAsync(string phoneNumber, int userId) => _repo.PhoneNumberExistsAsync(phoneNumber, userId);


    }
}
