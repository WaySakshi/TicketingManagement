using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingData.EntityModel.CheckList
{
    public class CheckListItem
    {
        public int Id { get; set; }

        public int CheckListId { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool? IsMandatory { get; set; }

        public DateTime? IsDeleted { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public virtual CheckList? CheckList { get; set; }
    }
}
