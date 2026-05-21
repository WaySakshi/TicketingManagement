using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    public class Item_BreakDown
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [ForeignKey("Item")]
        public int ItemId { get; set; }
        public int BreakDownId { get; set; }
        public string? Description { get; set; }
    }
}