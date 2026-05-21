using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Priority
{
    public class PriorityViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Priority Name is required")]
        [MaxLength(50)]
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
    }
}
