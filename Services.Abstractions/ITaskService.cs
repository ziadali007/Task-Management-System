using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResultDto>> GetAllTasksAsync();
        Task<DisplayTaskResultDto?> GetTaskByIdAsync(string id);
        Task CreateTaskAsync(AddTaskDto dto);
        Task<bool> ToggleCompletedAsync(string id);
    }
}
