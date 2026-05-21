using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.Holiday
{
    public class HolidayMasterViewModels
    {
        public int Id { get; set; }
        public string HolidayName { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int TotalDays { get; set; }
        public bool IsRecurringYearly { get; set; }
        public bool IsPaid { get; set; }
        public string? Workstation { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public List<int> DepartmentIds { get; set; } = new List<int>();
    }
}
