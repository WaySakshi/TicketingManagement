using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.TicketDetails
{
    public class TicketDashboardStatsDto
    {
        public int AllTickets { get; set; }
        public int ActiveTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int UnassignedTickets { get; set; }
        public int ActivePercentage { get; set; }
        public int ClosedPercentage { get; set; }
        public int InProgressPercentage { get; set; }
        public int UnassignedPercentage { get; set; }

        // NEW – User type wise totals
        public int AdminTickets { get; set; }
        public int CustomerTickets { get; set; }
        public int ServiceEngineerTickets { get; set; }
        public int SalesManTickets { get; set; }
        public int UserTickets { get; set; }

        //Chart Data
        public List<DailyTicketDto> DailyStatus { get; set; }
        public List<TicketAgeDto> TicketAge { get; set; }
        public List<PriorityDto> PriorityData { get; set; }
        public List<EngineerTicketDto> EngineerData { get; set; }

    }


    public class DailyTicketDto
    {
        public string Date { get; set; }
        public int Active { get; set; }
        public int InProgress { get; set; }
        public int Closed { get; set; }
    }

    public class TicketAgeDto
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }

    public class PriorityDto
    {
        public string Priority { get; set; }
        public int Count { get; set; }
    }

    public class EngineerTicketDto
    {
        public string EngineerName { get; set; }
        public int Count { get; set; }
    }

    public class TicketStatusChartDto
    {
        public string Date { get; set; }
        public int Active { get; set; }
        public int InProgress { get; set; }
        public int Closed { get; set; }
    }





    // Top 5 Breakdowns
    public class Top5BreakdownDto
    {
        public string BreakdownDescription { get; set; }
        public string Department { get; set; }
        public int NoOfOccurrence { get; set; }
    }

    // Machine Wise Downtime
    public class MachineDowntimeDto
    {
        public string MachineName { get; set; }
        public string Department { get; set; }
        public string DowntimeInHours { get; set; } // HH:MM format
    }

    // Overall Equipment Availability
    public class EquipmentAvailabilityDto
    {
        public string Department { get; set; }
        public int NoOfMachines { get; set; }
        public string TotalHours { get; set; } // e.g. "16x25x24=9600"
        public int AvailableHours { get; set; }
        public string Percentage { get; set; } // e.g. "98%"
    }

    // Pending Ticket (already bana hua)
    public class PendingTicketReportDto
    {
        public string DepartmentName { get; set; }
        public string ComplainType { get; set; }
        public int NoOfTickets { get; set; }
        public string AvgPendingHours { get; set; }
    }


    // PendingTicketByTypeDto.cs
    public class PendingTicketByTypeDto
    {
        public string ComplainType { get; set; }
        public int NoOfTickets { get; set; }
        public string AvgPendingHours { get; set; }
    }

    public class PendingDepartmentByTypeDto
    {
        public int TicketId { get; set; }
        public string DepartmentName { get; set; }
        public string MachineName { get; set; }
        public string PendingHours { get; set; }
        public DateTime CreatedOn { get; set; }
    }


}
