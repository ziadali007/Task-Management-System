using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class AddTaskDto
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Each Task Must Be Assigned To Category.")]
        public int CategoryId { get; set; }

        public bool Completed { get; set; }
        [Required(ErrorMessage = "Priority Is Required,Choose Task Priority(High || Medium|| Low.")]
        public string Priority { get; set; }

    }
}
