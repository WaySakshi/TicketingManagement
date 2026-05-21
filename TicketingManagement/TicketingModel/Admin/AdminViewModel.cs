using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Admin
{
    public class AdminViewModel
    {
        public int Id { get; set; }

        // a, b, c
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Name must contain at least 2 characters and a maximum of 50 characters.")]
        [RegularExpression(@"^[A-Za-z ]+$",
            ErrorMessage = "Only alphabets and spaces are allowed in Name.")]
        public string Name { get; set; }

        // d, e, f
        [Required(ErrorMessage = "Mobile Number is required.")]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Mobile Number must be exactly 10 digits.")]
        public string MobileNumber { get; set; }

        // g, h
        [Required(ErrorMessage = "Email ID is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid Email ID.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        // j, l
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(20, MinimumLength = 5,
            ErrorMessage = "Username must be between 5 and 20 characters.")]
        public string Username { get; set; }

        // m, n, o
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and contain uppercase, lowercase, number, and special character.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        // Optional
        public bool IsWhatsAppEnabled { get; set; } = false;

        // p, q
        [Required(ErrorMessage = "Status is required.")]
        public bool IsActive { get; set; } = true;
    }
}
