using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingData.EntityModel.Holiday
{
    public class HolidayMaster
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        // Holiday name maps to Scheduler.Title
        public string HolidayName { get; set; }

        // Start and End dates
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Scheduler-specific fields
        public bool IsAllDay { get; set; } = true;  // Kendo Scheduler needs this
        public string? RecurrenceRule { get; set; } // e.g., FREQ=YEARLY
        public string? RecurrenceException { get; set; }
        public int? RecurrenceID { get; set; }

        public string? StartTimezone { get; set; }
        public string? EndTimezone { get; set; }

        // Extra holiday fields
        public bool IsPaid { get; set; }
        public string? Category { get; set; }      // optional description/category
        public string? Workstation { get; set; }

        // Audit fields
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public ICollection<HolidayDepartment> HolidayDepartments { get; set; }
    }
}
