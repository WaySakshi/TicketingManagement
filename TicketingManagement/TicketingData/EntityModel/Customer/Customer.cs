namespace TicketingData.EntityModel.Customer
{
    public class Customer
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; set; }
        public string? AlternateEmail { get; set; }
        public string? AlternateMobile { get; set; }
        public string? AlternateName { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? Passwrod { get; set; }
        public string? Username { get; set; }
    }
}
