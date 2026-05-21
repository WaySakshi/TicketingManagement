namespace TicketingData.EntityModel
{
    public class UserAssignmet
    {
        public int Id { get; set; }

        public int ParentUserId { get; set; }

        public int ChildUserId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? IsDeleted { get; set; }
    }
}
