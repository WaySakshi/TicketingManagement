using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Customer
{
    public class CustomerViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Customer Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Customer Name must be between 2 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Only alphabets, numbers, and spaces are allowed.")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Mobile Number is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Mobile Number must be exactly 10 digits.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Only numeric values are allowed.")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Email ID is required.")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Please enter a valid Email ID.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(100)]
        public string? Username { get; set; }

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

        public string? BranchGridJson { get; set; }
        public List<CustomerBranchViewModel> createBranch { get; set; } = new();
        public string? SalesmanGridJson { get; set; }
        public List<SalesmanAssignViewModel> createUserSalesMen { get; set; } = new();
        public string? ServiceEnginnerGridJson { get; set; }
        public List<ServiceEngineerAssignViewModel> ServiceEngineers { get; set; } = new();

    }
}
