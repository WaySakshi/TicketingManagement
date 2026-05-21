using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Item
{
    public class ItemAdditionalFieldViewModel
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        public int ItemId { get; set; }
        public int AdditionalDetailId { get; set; }
        [StringLength(250)]
        public string? Value { get; set; }
    }
}
