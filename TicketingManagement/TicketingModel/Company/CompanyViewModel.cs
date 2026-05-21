using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Company
{
    public class CompanyViewModel
    {
        // NOT NULL
        public int Id { get; set; }
        // NOT NULL
        [Required(ErrorMessage = "Company Code is required")]
        public string CompanyCode { get; set; } = null!;

        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; } = null!;

        // NULLABLE
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits")]
        public string? Phone { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be exactly 10 digits")]
        public string? Mobile { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Pincode { get; set; }

        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }

        public string? LogoPath { get; set; }

        // FILE UPLOAD (NOT IN DB)
        public IFormFile? LogoFile { get; set; }

        // NOT NULL
        public bool IsActive { get; set; }
    }
}
