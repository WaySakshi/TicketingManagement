using System.ComponentModel.DataAnnotations;

namespace TicketingData.EntityModel
{
    public class TicketListViewDto
    {
        public int Id { get; set; }                       

        public string TicketNo { get; set; }              

        public string? CustomerName { get; set; }         

        public string ComplaintTypeName { get; set; }                                

        public string? Priority { get; set; }             
        public int? PriorityId { get; set; }             

        public int CreatedBy { get; set; }                

        public int StatusId { get; set; }                 

        public string? Description { get; set; }          

        public DateTime CreatedOn { get; set; }           

        public DateTime? ClosedOn { get; set; }           

        public string? AssignedToName { get; set; }             
        public DateTime? IsDeleted { get; set; }             
        public int? AssignedTo { get; set; }             
        public int? CustomerId { get; set; }             
        public string StatusName { get; set; }             
        public string UserTypeName { get; set; }             
        public string CreatedByName { get; set; }             
        public string CreatedByMobile { get; set; }
        public int? MachineId { get; set; }
        public string MachineName { get; set; }
        public int? ComplainReasonId { get; set; }
        [StringLength(500)]
        public string? Remark { get; set; }
        public string? ComplainReasonName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string? ItemName { get; set; }
        public decimal StandardTimeHrs { get; set; }
        public string? DepartmentName { get; set; }
        public decimal CompletedAndPendingHours { get; set; }
        public decimal Variation { get; set; }

        public string CompletedAndPendingHoursFormatted { get; set; }
        public string StandardTimeHrsFormatted { get; set; }
        public string VariationFormatted { get; set; }
    }
}
