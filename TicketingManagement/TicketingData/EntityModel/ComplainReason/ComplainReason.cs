using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel.ComplainReason
{
    public class ComplainReason
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string? Code { get; set; }
        public string? Desription { get; set; }
        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal StandardTimeHrs { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public int CreatedBy { get; set; }
        [Required]
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? IsDeleted { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? ComplaintTypeId { get; set; }
        public int? DepartmentId { get; set; }
    }
}