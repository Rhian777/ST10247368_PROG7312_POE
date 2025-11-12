using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312_MunicipalServices.Models
{
    public class EventItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Category { get; set; } 
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; } 
        public int Priority { get; set; } = 5; 
        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd} - {Title} ({Category})";
        }
    }
}
