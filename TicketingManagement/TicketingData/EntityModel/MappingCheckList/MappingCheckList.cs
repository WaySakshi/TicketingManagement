using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingData.EntityModel.MappingCheckList
{
    public class MappingCheckList
    {
        public int Id { get; set; }
        public int CheckListId { get; set; }
        public int MachineId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? IsDeleted { get; set; }

        [NotMapped]
        public string? CheckListName { get; set; }
        [NotMapped]
        public string? MachineName { get; set; }
    }
}
