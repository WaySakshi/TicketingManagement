using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Branch
{
    public class BranchViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Branch Name is required")]
        [MaxLength(50)]
        public string Name { get; set; }
        public int? CompanyId { get; set; }
        public bool IsActive { get; set; }
    }
}
