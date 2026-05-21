using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    public class TicketDetails
    {
        public int Id { get; set; }

        public string TicketNo { get; set; }

        public int? CustomerId { get; set; }

        public int ComplaintTypeId { get; set; }

        // Admin / Salesman / Customer
        public int CreatedBy { get; set; }

        // Support Engineer
        public int? AssignedTo { get; set; }

        public int StatusId { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public DateTime? ClosedOn { get; set; }

        public DateTime? IsDeleted { get; set; }

        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }
        public int? PriorityId { get; set; }
        public string? AlternateEmail { get; set; }
        public string? AlternateName { get; set; }
        public string? AlternateMobile { get; set; }
        public int? MachineId { get; set; }
        public int? ComplainReasonId { get; set; }
        [StringLength(500)]
        public string? Remark { get; set; }

        [NotMapped]
        public string? ProductSerialNumber { get; set; }
        [NotMapped]
        public string? ProductInvoiceNumber { get; set; }
        [NotMapped]
        public DateTime? ProductInvoiceDate { get; set; }
    }
}
