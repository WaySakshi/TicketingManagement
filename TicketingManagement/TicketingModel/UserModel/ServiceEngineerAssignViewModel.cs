using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.UserModel
{
    public class ServiceEngineerAssignViewModel
    {
        public int Id { get; set; }

        public int? SalesmanId { get; set; }
        public string SalesmanName { get; set; }

        public string Email { get; set; }
        public string Mobile { get; set; }

        [UIHint("ServiceEnginnerList")]
        public virtual ServiceEngineerDpDto ServiceEnginnerList { get; set; }

    }

    public class ServiceEngineerDpDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }

}
