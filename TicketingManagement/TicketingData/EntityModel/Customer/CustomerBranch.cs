using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingData.EntityModel.Customer
{
    public class CustomerBranch
    {
        public int Id { get; set; }

        public int BranchId { get; set; }

        public int CustomerId { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public DateTime? IsDeleted { get; set; }

        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? ContactPerson { get; set; }
    }
}
