
using System.ComponentModel.DataAnnotations;

namespace TicketingModel.UserModel
{
    public class SalesmanAssignViewModel
    {
        public int Id { get; set; }

        public int? SalesmanId { get; set; }
        public string SalesmanName { get; set; }

        public string Email { get; set; }
        public string Mobile { get; set; }

        [UIHint("SalesmanList")]
        public virtual SalesmanDropdownDto SalesmanList { get; set; }

    }


    public class SalesmanDropdownDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}
