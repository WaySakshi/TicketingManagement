using System.ComponentModel.DataAnnotations;

namespace TicketingModel.RoleModel
{
    public class RoleViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Role Name is required")]
        [MaxLength(50)]
        public string RoleName { get; set; }
        public bool IsActive { get; set; }

        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
    }
}
