namespace TicketingData.EntityModel
{
    public class TicketStatusLog
    {
        public int Id { get; set; }

        public DateTime? IsDeleted { get; set; }

        public int TicketId { get; set; }

        public int StatusId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }
}
