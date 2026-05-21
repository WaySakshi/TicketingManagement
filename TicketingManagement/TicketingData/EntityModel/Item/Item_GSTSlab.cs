using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    public class Item_GSTSlab
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [ForeignKey("Item")]
        public int ItemId { get; set; }
        public decimal AmountFrom { get; set; }
        public decimal AmountTo { get; set; }
        public decimal GSTPer { get; set; }
    }
}