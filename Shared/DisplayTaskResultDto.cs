using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
namespace Shared
{
    public class DisplayTaskResultDto : TaskResultDto
    {
        public string Priority { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Category_Id { get; set; } 

    }
}
