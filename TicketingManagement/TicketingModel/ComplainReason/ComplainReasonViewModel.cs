using System;
using System.ComponentModel.DataAnnotations;

namespace TicketingModel.ComplainReason
{
    public class ComplainReasonViewModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }

        [Required(ErrorMessage = "Please specify description")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 100 characters.")]
        [RegularExpression(@"^(?!\s*$).{2,100}$",
            ErrorMessage = "Description cannot contain only spaces.")]
        public string? Desription { get; set; }

        [Required(ErrorMessage = "Standard Time is required")]
        [Range(0.01, 999.99, ErrorMessage = "Standard Time must be between 0.01 and 999.99 hours")]
        public decimal StandardTimeHrs { get; set; }

        public bool IsActive { get; set; }
        public string? DepartmentName { get; set; }

        [Required(ErrorMessage = "Company is required")]
        public int? CompanyId { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "Branch is required")]
        public int? BranchId { get; set; }

        [Required(ErrorMessage = "Complaint Type is required")]
        public int? ComplaintTypeId { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
