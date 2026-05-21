namespace TicketingData.EntityModel
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        public DateTime? IsDeleted { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
    }
}
