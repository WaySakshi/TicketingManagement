using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.MappingCheckList
{
    public class MappingCheckListViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "CheckList is required")]
        public int? CheckListId { get; set; }

        [Required(ErrorMessage = "Machine is required")]
        public int? MachineId { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? IsDeleted { get; set; }

        public string? CheckListName { get; set; }
        public string? MachineName { get; set; }
    }
}
