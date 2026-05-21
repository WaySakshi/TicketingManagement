using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.TicketDetails
{
    public class TicketLog
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string? Code { get; set; }
        public string? CommentAndReolay { get; set; }
        public string? CommentAndReolayInternal { get; set; }
        public bool IsPrivate { get; set; }
        public string? CommentedBy { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ComplaintImageId { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
    }

    public class ListTicketLogViewModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? CommentAndReolay { get; set; }
        public string? CommentedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? UserName { get; set; }
        public string? UserId { get; set; }
    }
}
