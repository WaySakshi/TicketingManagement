namespace TicketingData.EntityModel
{
    public class TicketDetailsCheckList
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsMandatory { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? IsDeleted { get; set; }

        public virtual ICollection<TicketDetailsCheckListItem> CheckListItems { get; set; }
            = new List<TicketDetailsCheckListItem>();
    }
}
