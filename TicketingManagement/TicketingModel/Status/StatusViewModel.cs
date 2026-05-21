using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Status
{
    public class StatusViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please specify name")]
        [RegularExpression(@"^(?!\s*$)(?=.*[a-zA-Z]).*$", ErrorMessage = "Only spaces are not allowed. Please enter valid characters.")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long.")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Please specify company")]
        public int? CompanyId { get; set; }

        [Required(ErrorMessage = "Please specify branch")]
        public int? BranchId { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
