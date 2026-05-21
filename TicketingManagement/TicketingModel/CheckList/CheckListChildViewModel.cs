using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.CheckList
{
    public class CheckListChildViewModel
    {
        public int Id { get; set; }
        public int CheckListId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(500, ErrorMessage = "Name cannot exceed 500 characters")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Is Mandatory")]
        public bool? IsMandatory { get; set; }

        public DateTime? IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; }

        // ── View Helper ──
        public string? CheckListName { get; set; }
    }
}
