using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Categories : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public IEnumerable<Tasks> tasks { get; set; } = new List<Tasks>();
    }
}
