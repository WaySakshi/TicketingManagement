using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.TicketDetails
{
    public class TicketReplyViewModel
    {
        [Display(Name = "Date")]
        public DateTime Date { get; set; }

        [Display(Name = "Time")]
        public string Time { get; set; }

        [Display(Name = "Commented By")]
        public string CommentedBy { get; set; }

        [Display(Name = "Reply History")]
        public string Comment { get; set; }
    }
}
