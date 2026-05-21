using System.ComponentModel.DataAnnotations;

namespace TicketingModel.TaxMaster
{
    public class TaxMasterViewModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        [Required(ErrorMessage = "Please specify tax name")]
        [RegularExpression(@"^(?!\s*$)(?=.*[a-zA-Z]).*$", ErrorMessage = "Only spaces are not allowed. Please enter valid characters.")]
        [MaxLength(50)]
        public string Name { get; set; }
        public decimal Percentage { get; set; }
        [Required(ErrorMessage = "Please specify company")]
        public int? CompanyId { get; set; }
        [Required(ErrorMessage = "Please specify branch")]
        public int? BranchId { get; set; }
        public bool IsActive { get; set; }
    }
}