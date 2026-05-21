using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    [Table("Cpl_TicketLog")]
    public class Cpl_TicketLog
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        public int TicketId { get; set; }
        public string? Code { get; set; }
        public string? CommentAndReplay { get; set; }
        public string? CommentAndReolayInternal { get; set; }
        public bool IsPrivate { get; set; }
        public string? CommentedBy { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ComplaintImageId { get; set; }
        public string? WorkStation { get; set; }
        public string? MailSubject { get; set; }
        public string? MailTo { get; set; }
        public string? MailFrom { get; set; }
        public string? MailSentStatus { get; set; }
        public string? UserPassword { get; set; }
        public string? CC { get; set; }
        public string? UserType { get; set; }
        public string? UserMobileNo { get; set; }
    }
}
