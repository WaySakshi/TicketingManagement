using Kendo.Mvc.UI;

namespace TicketingModel.Holiday
{
    public class HolidaySchedulerViewModel: ISchedulerEvent
    {
        public int Id { get; set; }

        // Kendo Scheduler requires these:
        public string Title { get; set; }    // maps to HolidayName
        public DateTime Start { get; set; }  // maps to StartDate
        public DateTime End { get; set; }    // maps to EndDate
        public string Description { get; set; } // optional

        // Extra fields
        public bool IsAllDay { get; set; } = true; // Scheduler needs this
        public string RecurrenceRule { get; set; }
        public string RecurrenceException { get; set; }
        public int? RecurrenceID { get; set; }

        // ✅ Required by ISchedulerEvent
        public string StartTimezone { get; set; }
        public string EndTimezone { get; set; }

        // Extra holiday-specific fields
        public bool IsRecurringYearly { get; set; }
        public bool IsPaid { get; set; }
        public string? Workstation { get; set; }

        // Audit fields
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public List<int> DepartmentIds { get; set; } = new List<int>();
        //add by vms 
        public int? Attendee {  get; set; }
    }
}
