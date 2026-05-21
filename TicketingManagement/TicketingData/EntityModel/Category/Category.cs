using System.ComponentModel.DataAnnotations;

namespace TicketingData.EntityModel
{
    public class Category
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [Required(AllowEmptyStrings = false)]
        [StringLength(10)]
        public string Code { get; set; }
        [Required(AllowEmptyStrings = false)]
        [StringLength(50)]
        public string Name { get; set; }
        public decimal? Discount { get; set; }
        [StringLength(1000)]
        public string? Description { get; set; }
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}