using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.ComplainReason
{
    public class ComplainReasonExcelVM
    {
        public string CompanyName { get; set; }
        public string BranchName { get; set; }
        public string DepartmentName { get; set; }
        public string ComplaintTypeName { get; set; }
        public string Description { get; set; }
        public decimal StandardTimeHrs { get; set; }
        public bool IsActive { get; set; }
    }

}
