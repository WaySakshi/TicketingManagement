using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.TicketDetails
{
    public class AssignTicketViewModel
    {
        [Required]
        public int TicketId { get; set; }

        [Display(Name = "Ticket No")]
        public string TicketNo { get; set; }

        [Display(Name = "Date")]
        public DateTime TicketDate { get; set; }

        /* ---------- Assignment ---------- */

        [Required(ErrorMessage = "Service Engineer is required")]
        [Display(Name = "Assign To")]
        public int AssignedToId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        /* ---------- Ticket Data ---------- */

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Comment")]
        public string Comment { get; set; }

        /* ---------- Dropdown / Grid ---------- */

        public List<TicketReplyViewModel> ReplyHistory { get; set; } = new List<TicketReplyViewModel>();
    }
}
