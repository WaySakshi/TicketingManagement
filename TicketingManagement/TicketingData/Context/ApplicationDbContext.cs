using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Admin;
using TicketingData.EntityModel.CheckList;
using TicketingData.EntityModel.Company;
using TicketingData.EntityModel.ComplainReason;
using TicketingData.EntityModel.Customer;
using TicketingData.EntityModel.Holiday;
using TicketingData.EntityModel.MappingCheckList;
using TicketingData.EntityModel.Setting;
using TicketingData.EntityModel.Status;
using TicketingData.EntityModel.Tenant;

namespace TicketingData.Context
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        //private TenantModel? GetCurrentTenant()
        //{
        //    return _httpContextAccessor
        //               .HttpContext?.Items["Tenant"] as TenantModel;
        //}


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (_httpContextAccessor.HttpContext?.Items["Tenant"] is TenantModel tenant)
                {
                    optionsBuilder.UseSqlServer(tenant.ConnectionString);
                }
            }
        }


        //#region "--- OnModelCreating ---"
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    var tenant = GetCurrentTenant();


        //    if (tenant?.Identifier == "BBINDIA") 
        //    {
        //        //User table ke extra columns
        //        modelBuilder.Entity<User>()
        //            .Property(u => u.Gender)
        //            .HasColumnName("Gender");

        //        modelBuilder.Entity<User>()
        //            .Property(u => u.AlternateNumber)
        //            .HasColumnName("AlternateNumber");

        //        modelBuilder.Entity<User>()
        //            .Property(u => u.Relationship)
        //            .HasColumnName("Relationship");

        //        modelBuilder.Entity<User>()
        //            .Property(u => u.ConcernPerson)
        //            .HasColumnName("ConcernPerson");

        //        // TicketDetails table ke extra columns

        //        modelBuilder.Entity<TicketDetails>()
        //            .Property(t => t.ProductSerialNumber)
        //            .HasColumnName("ProductSerialNumber");

        //        modelBuilder.Entity<TicketDetails>()
        //            .Property(t => t.ProductInvoiceNumber)
        //            .HasColumnName("ProductInvoiceNumber");

        //        modelBuilder.Entity<TicketDetails>()
        //            .Property(t => t.ProductInvoiceDate)
        //            .HasColumnName("ProductInvoiceDate");
        //    }
        //}
        //#endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ... existing configurations ...

            modelBuilder.Entity<TicketDetailsCheckList>(entity =>
            {
                entity.ToTable("TicketDetailsCheckList");  
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<TicketDetailsCheckListItem>(entity =>
            {
                entity.ToTable("TicketDetailsCheckListItem");  
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.IsDone).HasDefaultValue(false);
            });
        }

        #region "--- DbSet ---"
        public DbSet<Company> Company { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Setting> Setting { get; set; }
        public DbSet<Designation> Designation { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Branch> Branch { get; set; }
        public DbSet<ComplaintType> ComplaintType { get; set; }
        public DbSet<Priority> Priority { get; set; }
        public DbSet<CustomerSalesPerson> CustomerSalesPerson { get; set; }
        public DbSet<CustomerServiceEngineer> CustomerServiceEngineer { get; set; }
        public DbSet<Admin> Admin { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<CustomerBranch> CustomerBranch { get; set; }
        public DbSet<UserAssignmet> UserAssignmet { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<SubCategory> SubCategory { get; set; }
        public DbSet<Brand> Brand { get; set; }
        public DbSet<Size> Size { get; set; }
        public DbSet<Color> Color { get; set; }
        public DbSet<Quality> Quality { get; set; }
        public DbSet<MeasurementUnit> MeasurementUnit { get; set; }
        public DbSet<TaxMaster> TaxMaster { get; set; }
        public DbSet<AdditionalField> AdditionalField { get; set; }
        public DbSet<TicketDetails> TicketDetails { get; set; }
        public DbSet<EntityModel.Document.Document> Document { get; set; }
        public DbSet<ComplainReason> ComplainReason { get; set; }
        public DbSet<UserType> UserType { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<UserDepartment> UserDepartment { get; set; }
        public DbSet<Item> Item { get; set; }
        public DbSet<BarCodePrintingType> BarCodePrintingType { get; set; }
        public DbSet<ItemType> ItemType { get; set; }
        public DbSet<ItemAdditionalFields> ItemAdditionalFields { get; set; }
        public DbSet<Item_TaxCategory> Item_TaxCategory { get; set; }
        public DbSet<Item_GSTSlab> Item_GSTSlab { get; set; }
        public DbSet<Item_BreakDown> Item_BreakDown { get; set; }
        public DbSet<TicketStatusLog> TicketStatusLog { get; set; }
        public DbSet<Cpl_TicketLog> Cpl_TicketLog { get; set; }
        public DbSet<HolidayMaster> HolidayMaster { get; set; }
        public DbSet<HolidayDepartment> HolidayDepartment { get; set; }
        public DbSet<CheckList> CheckList { get; set; }
        public DbSet<CheckListItem> CheckListItem { get; set; }
        public DbSet<MappingCheckList> MappingCheckList { get; set; }
        public DbSet<SupportiveElectricalEngineer> SupportiveElectricalEngineer { get; set; }
        public DbSet<SupportiveMechanicalEngineer> SupportiveMechanicalEngineer { get; set; }
        public DbSet<TicketDetailsCheckList> TicketDetailsCheckList { get; set; }
        public DbSet<TicketDetailsCheckListItem> TicketDetailsCheckListItem { get; set; }

        #endregion

    }
}
