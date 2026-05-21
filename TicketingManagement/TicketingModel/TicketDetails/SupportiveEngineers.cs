using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.TicketDetails
{
    public class SupportiveElectricalEngineerViewModel
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int EngineerId { get; set; }

        [UIHint("EngineerList")]
        public virtual EngineerDto EngineerList { get; set; }
        [UIHint("StatusList")]
        public virtual StatusDto StatusList { get; set; }

        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public int? StatusId { get; set; }
        public DateTime? IsDeleted { get; set; }
    }

    // ==================== MECHANICAL ====================
    public class SupportiveMechanicalEngineerViewModel
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int EngineerId { get; set; }

        [UIHint("EngineerList")]
        public virtual EngineerDto EngineerList { get; set; }

        [UIHint("StatusList")]
        public virtual StatusDto StatusList { get; set; }

        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public int? StatusId { get; set; }
        public DateTime? IsDeleted { get; set; }
    }

    // ==================== DTO (same as BreakDownDto) ====================
    public class EngineerDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNo{ get; set; }
    }
    public class StatusDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
    }
    public class CheckStatusDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
    }

    public class ChecklistItemViewModel
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int ChecklistId { get; set; }
        public string ChecklistDescription { get; set; }
        public bool? IsMandatory { get; set; }
        public bool IsDone { get; set; }
        public string? Remarks { get; set; }
    }


    public class ChecklistItemSaveDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int ChecklistId { get; set; }
        public bool IsDone { get; set; }
        public bool? IsMandatory { get; set; }
        public string? Remarks { get; set; }
    }

    public class SupportiveElectricalEngineerSaveDto
    {
        public int Id { get; set; }  // 0 = naya row
        public int TicketId { get; set; }
        public int EngineerId { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public int? StatusId { get; set; }
    }

    public class SupportiveMechanicalEngineerSaveDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int EngineerId { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public int? StatusId { get; set; }
    }
}
