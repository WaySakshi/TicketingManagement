using System.ComponentModel.DataAnnotations;

namespace TicketingModel.Item
{
    public class BreakDownViewModel
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int BreakDownId { get; set; }
        [UIHint("BreakDownList")]
        public virtual BreakDownDto BreakDownList { get; set; }
        public string? Description { get; set; }
    }

    public class BreakDownDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
    }
}