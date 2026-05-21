using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TicketingBusiness.AdditionalFieldService;
using TicketingBusiness.AdminService;
using TicketingBusiness.BranchService;
using TicketingBusiness.BrandService;
using TicketingBusiness.CategoryService;
using TicketingBusiness.CheckListService;
using TicketingBusiness.ColorService;
using TicketingBusiness.CompanyService;
using TicketingBusiness.ComplainReasonService;
using TicketingBusiness.ComplaintTypeService;
using TicketingBusiness.CustomerService;
using TicketingBusiness.DepartmentService;
using TicketingBusiness.DesignationService;
using TicketingBusiness.DocumentService;
using TicketingBusiness.EmailService;
using TicketingBusiness.HolidayService;
using TicketingBusiness.ItemService;
using TicketingBusiness.LoginServices;
using TicketingBusiness.MappingCheckListService;
using TicketingBusiness.MeasurementUnitService;
using TicketingBusiness.PriorityService;
using TicketingBusiness.QualityService;
using TicketingBusiness.RoleService;
using TicketingBusiness.setting;
using TicketingBusiness.SizeService;
using TicketingBusiness.StatusService;
using TicketingBusiness.SubCategoryService;
using TicketingBusiness.TaxMasterService;
using TicketingBusiness.TenantServices;
using TicketingBusiness.TicketService;
using TicketingBusiness.UserService;
using TicketingData.AdditionalFieldRepository;
using TicketingData.AdminRepository;
using TicketingData.BranchRepository;
using TicketingData.BrandRepository;
using TicketingData.CategoryRepository;
using TicketingData.CheckListRepository;
using TicketingData.ColorRepository;
using TicketingData.CompanyRepository;
using TicketingData.ComplainReasonRepository;
using TicketingData.ComplaintTypeRepository;
using TicketingData.CustomerRepository;
using TicketingData.DepartmentRepository;
using TicketingData.DesignationRepository;
using TicketingData.DocumentRepository;
using TicketingData.EntityModel;
using TicketingData.HolidayRepository;
using TicketingData.ItemRepository;
using TicketingData.LoginRepository;
using TicketingData.MappingCheckListRepository;
using TicketingData.MeasurementUnitRepository;
using TicketingData.PriorityRepository;
using TicketingData.QualityRepository;
using TicketingData.RoleRepository;
using TicketingData.SettingRepository;
using TicketingData.SizeRepository;
using TicketingData.StatusRepository;
using TicketingData.SubCategoryRepository;
using TicketingData.TaxMasterRepository;
using TicketingData.TenantRepository;
using TicketingData.TicketRepository;
using TicketingData.UserRepository;

namespace BarcodeUtility.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            // User services
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            // Role services
            services.AddScoped<IRoleService, RoleService>();

            // Login services
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
          
            //Tenant services
            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<ITenantRepository, TenantRepository>();

            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<ISettingRepository, SettingRepository>();

            services.AddScoped<IDesignationRepository, DesignationRepository>();
            services.AddScoped<IDesignationService, DesignationService>();

            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();

            services.AddScoped<IBranchRepository, BranchRepository>();
            services.AddScoped<IBranchService, BranchService>();

            services.AddScoped<IPriorityRepository, PriorityRepository>();
            services.AddScoped<IPriorityService, PriorityService>();

            services.AddScoped<IComplaintTypeRepository, ComplaintTypeRepository>();
            services.AddScoped<IComplaintTypeService, ComplaintTypeService>();

            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<ICompanyService, CompanyService>();

            services.AddScoped<IAdminRepository, AdminRepository>();
            services.AddScoped<IAdminService, AdminService>();

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICustomerService, CustomerService>();
            
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICategoryService, CategoryService>();

            services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
            services.AddScoped<ISubCategoryService, SubCategoryService>();
            
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<IBrandService, BrandService>();

            services.AddScoped<ISizeRepository, SizeRepository>();
            services.AddScoped<ISizeService, SizeService>();

            services.AddScoped<IColorRepository, ColorRepository>();
            services.AddScoped<IColorService, ColorService>();

            services.AddScoped<IQualityRepository, QualityRepository>();
            services.AddScoped<IQualityService, QualityService>();

            services.AddScoped<IMeasurementUnitRepository, MeasurementUnitRepository>();
            services.AddScoped<IMeasurementUnitService, MeasurementUnitService>();

            services.AddScoped<ITaxMasterRepository, TaxMasterRepository>();
            services.AddScoped<ITaxMasterService, TaxMasterService>();

            services.AddScoped<IAdditionalFieldRepository, AdditionalFieldRepository>();
            services.AddScoped<IAdditionalFieldService, AdditionalFieldService>();

            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<ITicketService, TicketService>();

            services.AddScoped<IComplainReasonRepository, ComplainReasonRepository>();
            services.AddScoped<IComplainReasonService, ComplainReasonService>();

            services.AddScoped<IStatusService, StatusService>();
            services.AddScoped<IStatusRepository, StatusRepository>();

            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IDocumentService, DocumentService>();

            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<IItemService, ItemService>();

            services.AddScoped<IHolidayRepository, HolidayRepository>();
            services.AddScoped<IHolidayService, HolidayService>();

            services.AddScoped<ICheckListRepository, CheckListRepository>();
            services.AddScoped<ICheckListService, CheckListService>();           

            services.AddScoped<IMappingCheckListRepository, MappingCheckListRepository>();
            services.AddScoped<IMappingCheckListService, MappingCheckListService>();

            services.AddTransient<IEmailService, EmailService>();
            return services;
        }
    }
}
