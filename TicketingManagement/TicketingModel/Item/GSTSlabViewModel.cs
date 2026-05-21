namespace TicketingModel.Item
{
    public class GSTSlabViewModel
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public decimal AmountFrom { get; set; }
        public decimal AmountTo { get; set; }
        public decimal GSTPer { get; set; }
    }
}