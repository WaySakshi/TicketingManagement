using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingData.EntityModel
{
    public class SupportiveMechanicalEngineer
    {
        public int Id { get; set; }
        public int TicketId { get; set; }      
        public int EngineerId { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public int? StatusId { get; set; }
        public DateTime? IsDeleted { get; set; }
    }
}
