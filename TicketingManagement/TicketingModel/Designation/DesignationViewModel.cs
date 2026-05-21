//using System.ComponentModel.DataAnnotations;

//namespace TicketingModel.Designation
//{
//    //public class DesignationViewModel
//    //{
//    //    public int Id { get; set; }
//    //    [Required(ErrorMessage = "Designation Name is required")]
//    //    [MaxLength(50)]
//    //    public string Name { get; set; }
//    //    public bool IsActive { get; set; }

//    //    public int? CompanyId { get; set; }
//    //    public int? BranchId { get; set; }
//    //}

//}

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TicketingModel.Designation
{
    public class DesignationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Designation Name is required.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Designation Name must contain at least 2 characters and cannot exceed 50 characters.")]

        // Allow only alphabets and single spaces (no numbers/special chars)
        [RegularExpression(@"^[A-Za-z]+( [A-Za-z]+)*$",
            ErrorMessage = "Only alphabets and spaces are allowed in Designation Name.")]

        // No leading or trailing spaces
        [CustomValidation(typeof(DesignationViewModel), nameof(ValidateNameSpacing))]
        public string Name { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public bool IsActive { get; set; }

        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }

        // ---------------- Custom Validators ----------------

        public static ValidationResult ValidateNameSpacing(string name, ValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ValidationResult.Success;

            if (name.StartsWith(" ") || name.EndsWith(" "))
                return new ValidationResult("Designation Name should not start or end with spaces.");

            return ValidationResult.Success;
        }
    }
}

