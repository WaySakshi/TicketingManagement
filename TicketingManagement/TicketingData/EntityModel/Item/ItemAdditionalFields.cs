using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    public class ItemAdditionalFields
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        [ForeignKey("Item")]
        public int ItemId { get; set; }
        public int AdditionalDetailId { get; set; }
        [StringLength(250)]
        public string Value { get; set; }
    }
}
