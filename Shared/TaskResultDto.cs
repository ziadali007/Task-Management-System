using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class TaskResultDto
    {
        public string Id { get; set; }
        public string? Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Completed { get; set; }

    }
}
