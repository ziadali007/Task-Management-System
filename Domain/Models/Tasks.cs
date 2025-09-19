using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public enum Priority
    {
        High,
        Medium,
        Low
    };
    public class Tasks : BaseEntity<string>
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        public int Category_Id { get; set; }

        public Categories? Category { get; set; }

        public Priority Priority { get; set; }

        
        public bool Completed { get; set; } = false;

        public string? Image_Url { get; set; } = string.Empty;
    }
}
