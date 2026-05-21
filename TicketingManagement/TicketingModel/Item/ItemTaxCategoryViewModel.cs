namespace TicketingModel.Item
{
    public class ItemTaxCategoryViewModel
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        public int ItemId { get; set; }
        public int TaxCategoryId { get; set; }
        public decimal Percentage { get; set; }
    }
}
