using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TicketingModel.UserModel
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only letters.")]
        [MaxLength(25)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Remote("IsPhoneNumberExists", "User", ErrorMessage = "Phone Number already exists", AdditionalFields = "Id")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits.")]
        [MaxLength(10)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [Remote("IsEmailExists", "User", ErrorMessage = "Email already exists", AdditionalFields = "Id")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Email must be a Gmail address.")]
        [MaxLength(50)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [Remote("IsUserNameExists", "User", ErrorMessage = "User already exists", AdditionalFields = "Id")]
        [MaxLength(20)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [MaxLength(15)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [MaxLength(15)]
        public string ConfirmPassword { get; set; }

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Role is required.")]
        public int? RoleId { get; set; }
        public bool IsWhatsAppEnabled { get; set; }
        public int? DesignationId { get; set; }
        public int? DepartmentId { get; set; }
        public string? WorkStation { get; set; }
        public int CreatedBy { get; set; } = 1;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public string? RoleName { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? UserTypeId { get; set; }
        public int? ComplaintTypeId { get; set; }
        public List<int> DepartmentIds { get; set; } = new List<int>();

        // only for CUSTOMER

        public string? BranchGridJson { get; set; }
        public List<CustomerBranchViewModel> createBranch { get; set; } = new();

        //public string? SalesmanGridJson { get; set; }
        //public List<SalesmanAssignViewModel> createUserSalesMen { get; set; } = new();
        //public string? ServiceEnginnerGridJson { get; set; }
        //public List<ServiceEngineerAssignViewModel> ServiceEngineers { get; set; } = new();

        public string? SalesmanGridJson { get; set; }
        public List<SalesmanAssignViewModel> createUserSalesMen { get; set; } = new();
        public string? ServiceEnginnerGridJson { get; set; }
        public List<ServiceEngineerAssignViewModel> ServiceEngineers { get; set; } = new();

        public string? AssignUserGridJson { get; set; }
        public List<UserAssignViewModel> AssignUsers { get; set; } = new();

        // For Send FCM Notification on mobile
        public string? DeviceId { get; set; }
        public string? DeviceToken { get; set; }
        public string? Gender { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Alternate number must be 10 digits.")]
        public string? AlternateNumber { get; set; }
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Relationship must contain only letters.")]
        public string? Relationship { get; set; }

        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Concern Person must contain only letters.")]
        public string? ConcernPerson { get; set; }
    }


    public enum Gender
    {
        [Display(Name = "Male")]
        M,

        [Display(Name = "Female")]
        F,

        [Display(Name = "Transgender")]
        T,

        [Display(Name = "Other")]
        O
    }
}
