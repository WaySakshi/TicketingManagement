using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TicketingModel.TicketDetails
{
    public class TicketDetailsViewModel
    {
        /* ---------- Primary ---------- */

        public int Id { get; set; }

        [Display(Name = "Ticket No")]
        public string? TicketNo { get; set; }

        /* ---------- Relations ---------- */

        [Required(ErrorMessage = "Customer is required")]
        public int? CustomerId { get; set; }

        [Required(ErrorMessage = "Complaint type is required")]
        public int? ComplaintTypeId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [Display(Name = "Status")]
        public int StatusId { get; set; }

        [Display(Name = "Assigned To")]
        public int? AssignedTo { get; set; }

        /* ---------- Contact Details ---------- */

        [Required]
        [StringLength(10, ErrorMessage = "Mobile number must be 10 digits or less")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Mobile number must contain only digits (0-9)")]
        public string Mobile { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Alternate mobile must be 10 digits or less")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Alternate mobile must contain only digits (0-9)")]
        public string? AlternateMobile { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid alternate email format")]
        [Display(Name = "Alternate Email")]
        public string? AlternateEmail { get; set; }

        [Display(Name = "Alternate Name")]
        public string? AlternateName { get; set; }

        /* ---------- Content ---------- */

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Comment is required")]
        [StringLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters")]
        public string Comment { get; set; } = string.Empty;

        /* ---------- Flags ---------- */

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        /* ---------- Audit ---------- */

        [Display(Name = "Created By")]
        public int CreatedBy { get; set; }

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        [Display(Name = "Closed On")]
        public DateTime? ClosedOn { get; set; }

        /* ---------- Scope ---------- */

        public int? CompanyId { get; set; }

        [Display(Name = "Branch")]
        public int? BranchId { get; set; }

        /* ---------- View Helpers (Read-only UI helpers) ---------- */

        [Display(Name = "Customer")]
        public string? CustomerName { get; set; }

        [Display(Name = "Complaint Type")]
        public string? ComplaintTypeName { get; set; }

        [Display(Name = "Status")]
        public string? StatusName { get; set; }

        [Display(Name = "Assigned To")]
        public string? AssignedToName { get; set; }
        public List<IFormFile> TicketImages { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedByMobile { get; set; }

        public int? MachineId { get; set; }
        public string MachineName { get; set; }

        public int? ComplainReasonId { get; set; }
        public int? PriorityId { get; set; }

        [StringLength(500)]
        public string? Remark { get; set; }
        public string? ComplainReasonName { get; set; }
        public string? ItemName { get; set; }
        public decimal StandardTimeHrs { get; set; }
        public string? DepartmentName { get; set; }
        public decimal CompletedAndPendingHours { get; set; }
        public decimal Variation { get; set; }

        public string CompletedAndPendingHoursFormatted { get; set; }
        public string StandardTimeHrsFormatted { get; set; }
        public string VariationFormatted { get; set; }

        public string CreatedOnFormatted => CreatedOn.ToString("dd/MM/yyyy HH:mm:ss");

        public string? ProductSerialNumber { get; set; }
        public string? ProductInvoiceNumber { get; set; }
        public DateTime? ProductInvoiceDate { get; set; }
        public string? SupportiveElectricalListJson { get; set; }
        public string? SupportiveMechanicalListJson { get; set; }
        public string? CheckListJson { get; set; }
        public List<SupportiveElectricalEngineerViewModel>? SupportiveElectricalEngineerViewModel { get; set; }
        public List<SupportiveMechanicalEngineerViewModel>? SupportiveMechanicalEngineerViewModel { get; set; }
        public List<ChecklistItemViewModel>? ChecklistItemViewModel { get; set; }
    

    }
}
