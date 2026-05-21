using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Department
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Department Name is required")]
        [MaxLength(50)]
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
    }
}
