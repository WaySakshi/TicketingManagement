using AutoMapper;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Admin;
using TicketingData.EntityModel.CheckList;
using TicketingData.EntityModel.Company;
using TicketingData.EntityModel.ComplainReason;
using TicketingData.EntityModel.Customer;
using TicketingData.EntityModel.Document;
using TicketingData.EntityModel.Holiday;
using TicketingData.EntityModel.MappingCheckList;
using TicketingData.EntityModel.Setting;
using TicketingData.EntityModel.Status;
using TicketingModel.AdditionalField;
using TicketingModel.Admin;
using TicketingModel.Branch;
using TicketingModel.Brand;
using TicketingModel.Category;
using TicketingModel.CheckList;
using TicketingModel.Color;
using TicketingModel.Company;
using TicketingModel.ComplainReason;
using TicketingModel.ComplaintType;
using TicketingModel.Customer;
using TicketingModel.Department;
using TicketingModel.Designation;
using TicketingModel.Document;
using TicketingModel.Holiday;
using TicketingModel.Item;
using TicketingModel.MappingCheckList;
using TicketingModel.MeasurementUnit;
using TicketingModel.Priority;
using TicketingModel.Quality;
using TicketingModel.RoleModel;
using TicketingModel.Setting;
using TicketingModel.Size;
using TicketingModel.Status;
using TicketingModel.SubCategory;
using TicketingModel.TaxMaster;
using TicketingModel.TicketDetails;
using TicketingModel.UserModel;

namespace TicketingBusiness.Specifications
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mapping
            CreateMap<User, UserViewModel>().ReverseMap();
            // User List Mapping (for grid/list views)
            CreateMap<User, UserListViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ReverseMap();

            // Role Mapping
            CreateMap<Role, RoleViewModel>().ReverseMap();
            CreateMap<Setting, SettingViewModel>().ReverseMap();
            CreateMap<Designation, DesignationViewModel>().ReverseMap();
            CreateMap<Department, DepartmentViewModel>().ReverseMap();
            CreateMap<Branch, BranchViewModel>().ReverseMap();
            CreateMap<Priority, PriorityViewModel>().ReverseMap();
            CreateMap<ComplaintType, ComplaintTypeViewModel>().ReverseMap();
            CreateMap<Company, CompanyViewModel>()
                 .ForMember(d => d.LogoFile, o => o.Ignore());

            CreateMap<CompanyViewModel, Company>()
                .ForMember(d => d.LogoPath, o => o.MapFrom(s => s.LogoPath))
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Id));

            CreateMap<Admin, AdminViewModel>().ReverseMap();
            CreateMap<Customer, CustomerViewModel>().ReverseMap();

            CreateMap<Category, CategoryViewModel>().ReverseMap();

            CreateMap<SubCategory, SubCategoryViewModel>().ReverseMap();
            CreateMap<SubCategory, SubCategoryViewModel>().ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            CreateMap<SubCategoryViewModel, SubCategory>().ForMember(dest => dest.Category, opt => opt.Ignore());

            CreateMap<Brand, BrandViewModel>().ReverseMap();
            CreateMap<Size, SizeViewModel>().ReverseMap();
            CreateMap<Color, ColorViewModel>().ReverseMap();
            CreateMap<Quality, QualityViewModel>().ReverseMap();
            CreateMap<MeasurementUnit, MeasurementUnitViewModel>().ReverseMap();
            CreateMap<TaxMaster, TaxMasterViewModel>().ReverseMap();
            CreateMap<AdditionalField, AdditionalFieldViewModel>().ReverseMap();
            CreateMap<TicketDetails, TicketDetailsViewModel>().ReverseMap().ForMember(d => d.CustomerId, opt => opt.Ignore());
            CreateMap<TicketListViewDto, TicketDetailsViewModel>().ReverseMap();

            CreateMap<ComplainReason, ComplainReasonViewModel>().ReverseMap();
            CreateMap<Status, StatusViewModel>().ReverseMap();


            CreateMap<ItemType, ItemTypeViewModel>().ReverseMap();
            CreateMap<BarCodePrintingType, BarCodePrintingTypeViewModel>().ReverseMap();

            CreateMap<Item, ItemViewModel>().ReverseMap();
            CreateMap<Item, ItemViewModel>().ReverseMap()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.CategoryName))
                .ForMember(dest => dest.SubCategory, opt => opt.MapFrom(src => src.SubCategoryName))
                .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.BrandName))
                .ForMember(dest => dest.Color, opt => opt.MapFrom(src => src.ColorName))
                .ForMember(dest => dest.Size, opt => opt.MapFrom(src => src.SizeName))
                .ForMember(dest => dest.Quality, opt => opt.MapFrom(src => src.QualityName));
            CreateMap<ItemViewModel, Item>()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.SubCategory, opt => opt.Ignore())
                .ForMember(dest => dest.Brand, opt => opt.Ignore())
                .ForMember(dest => dest.Color, opt => opt.Ignore())
                .ForMember(dest => dest.Size, opt => opt.Ignore())
                .ForMember(dest => dest.Quality, opt => opt.Ignore());


            CreateMap<ItemAdditionalFields, ItemAdditionalFieldViewModel>().ReverseMap();
            CreateMap<Item_TaxCategory, ItemTaxCategoryViewModel>().ReverseMap();
            CreateMap<Item_GSTSlab, GSTSlabViewModel>().ReverseMap();
            CreateMap<Item_BreakDown, BreakDownViewModel>().ReverseMap();
            CreateMap<Document, DocumentViewModel>().ReverseMap();
            CreateMap<Item_BreakDown, BreakDownDto>().ReverseMap();

            CreateMap<HolidayMaster, HolidaySchedulerViewModel>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.HolidayName))
            .ForMember(dest => dest.Start, opt => opt.MapFrom(src => src.StartDate))
            .ForMember(dest => dest.End, opt => opt.MapFrom(src => src.EndDate));

            CreateMap<HolidaySchedulerViewModel, HolidayMaster>()
                .ForMember(dest => dest.HolidayName, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.Start))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.End));

            CreateMap<CheckList, CheckListViewModel>().ReverseMap();
            CreateMap<MappingCheckList, MappingCheckListViewModel>().ReverseMap();



        }
    }
}
