using System.ComponentModel.DataAnnotations;

namespace TicketingModel.ComplaintType
{
    public class ComplaintTypeViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "ComplaintType Name is required")]
        [MaxLength(50)]
        public string Name { get; set; }
        public string? Code { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public bool IsActive { get; set; }

        public string Text => $"{Code} - {Name}";
    }
}
