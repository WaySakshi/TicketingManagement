using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketingModel.Document
{
    public class DocumentViewModel
    {
        public int Id { get; set; }

        public DateTime? IsDeleted { get; set; }

        public string Directory { get; set; }

        public string Name { get; set; }

        public Guid UniqueName { get; set; }

        public string Extention { get; set; }

        public int Size { get; set; }

        public string ContentType { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public string ServerPath { get; set; }

        public int? SourceId { get; set; }

        public string? Source { get; set; }
    }
}
