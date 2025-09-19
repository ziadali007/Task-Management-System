using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await serviceManager.TaskService.GetAllTasksAsync();
            if(tasks is null) throw new NotFoundException("No Tasks Found");
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(string id)
        {
            var task = await serviceManager.TaskService.GetTaskByIdAsync(id);
            if (task is null) throw new NotFoundException("Task Not Found");
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] AddTaskDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            if (dto is null) return BadRequest("Task data is null");
            await serviceManager.TaskService.CreateTaskAsync(dto);
            return Ok(dto);
        }

        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> Toggle(string id)
        {
            var result = await serviceManager.TaskService.ToggleCompletedAsync(id);
            return result ? NoContent() : NotFound($"Task with {id} Not Found");
        }
    }
}
