using System.ComponentModel.DataAnnotations;

namespace TicketingData.EntityModel.Status
{
    public class Status
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public DateTime? IsDeleted { get; set; }

        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }
    }
}
