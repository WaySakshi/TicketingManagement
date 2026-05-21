using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.CheckList
{
    public class CheckListViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please specify name")]
        [RegularExpression(@"^(?!\s*$)(?=.*[a-zA-Z]).*$", ErrorMessage = "Only spaces are not allowed. Please enter valid characters.")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long.")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please specify if mandatory")]
        public bool IsMandatory { get; set; }

        public DateTime CreatedOn { get; set; }

        public List<CheckListChildViewModel> Children { get; set; }  = new List<CheckListChildViewModel>();
    }
}
