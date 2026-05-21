namespace TicketingData.EntityModel
{
    public class TicketDetailsCheckListItem
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public bool IsDone { get; set; } = false;
        public int CheckListId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool? IsMandatory { get; set; }
        public DateTime? IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Remarks { get; set; }
       // public string? EngineerType { get; set; }

        public virtual TicketDetailsCheckList? CheckList { get; set; }
    }
}
