using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel.Holiday
{
    public class HolidayDepartment
    {
        public int Id { get; set; }
        public int HolidayId { get; set; }
        public int DepartmentId { get; set; }

        // Navigation
        [ForeignKey("HolidayId")]
        public HolidayMaster HolidayMaster { get; set; }
    }
}
