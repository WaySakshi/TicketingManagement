
using System.ComponentModel.DataAnnotations;

namespace TicketingModel.UserModel
{
    public class UserAssignViewModel
    {
        public int Id { get; set; }
        public int? AssignUserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string RoleName { get; set; }

        [UIHint("UserAssignList")]
        public virtual UserAssignDropdownDto UserAssignList { get; set; }

    }


    public class UserAssignDropdownDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string RoleName { get; set; }
    }
}
