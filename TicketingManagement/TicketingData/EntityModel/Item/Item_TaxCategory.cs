using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    public class Item_TaxCategory
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [ForeignKey("Item")]
        public int ItemId { get; set; }
        [ForeignKey("TaxMaster")]
        public int TaxCategoryId { get; set; }
        public decimal Percentage { get; set; }
    }
}
