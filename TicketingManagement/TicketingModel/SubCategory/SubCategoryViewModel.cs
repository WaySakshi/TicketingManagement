using System.ComponentModel.DataAnnotations;

namespace TicketingModel.SubCategory
{
    public class SubCategoryViewModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        [Required(ErrorMessage = "Please specify category")]
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        [Required(ErrorMessage = "Please specify sub category name")]
        [RegularExpression(@"^(?!\s*$)(?=.*[a-zA-Z]).*$", ErrorMessage = "Only spaces are not allowed. Please enter valid characters.")]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(1000)]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Please specify company")]
        public int? CompanyId { get; set; }
        [Required(ErrorMessage = "Please specify branch")]
        public int? BranchId { get; set; }
        public bool IsActive { get; set; }
    }
}