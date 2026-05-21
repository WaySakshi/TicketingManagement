using System.ComponentModel.DataAnnotations;

namespace TicketingModel.UserModel
{
    public class CustomerBranchViewModel
    {
        public int Id { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }

        [UIHint("BranchList")]
        public virtual BranchDropdownDto BranchList { get; set; }
    }

    public class BranchDropdownDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
    }
}
