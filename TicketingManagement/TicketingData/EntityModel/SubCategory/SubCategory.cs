using System.ComponentModel.DataAnnotations;

namespace TicketingData.EntityModel
{
    public class SubCategory
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [Required(AllowEmptyStrings = false)]
        [StringLength(10)]
        public string Code { get; set; }
        public int CategoryId { get; set; }
        [Required(AllowEmptyStrings = false)]
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(1000)]
        public string? Description { get; set; }
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Category Category { get; set; }
    }
}