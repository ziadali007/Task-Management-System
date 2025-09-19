using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using Services.Abstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TaskService(IMapper mapper,IUnitOfWork unitOfWork) : ITaskService
    {
        public async Task<IEnumerable<TaskResultDto>> GetAllTasksAsync()
        {
            var tasks= await unitOfWork.GetRepository<Tasks, string>().GetAllAsync();
            var result = mapper.Map<IEnumerable<TaskResultDto>>(tasks);
            return result;
        }

        public async Task<DisplayTaskResultDto?> GetTaskByIdAsync(string id)
        {
            var task= await unitOfWork.GetRepository<Tasks, string>().GetByIdAsync(id);
            if (task == null) throw new TaskNotFoundException("Task Not Found");
            var result = mapper.Map<DisplayTaskResultDto>(task);
            return result;
        }

        public async Task CreateTaskAsync(AddTaskDto dto)
        {
            var task = mapper.Map<Tasks>(dto);
            await unitOfWork.GetRepository<Tasks, string>().AddAsync(task);
            task.Image_Url= "images/TaskManagement.jpg";
            var result=await unitOfWork.SaveChangesAsync();
            if (result == 0) throw new Exception("Failed to create task");
        }
        public async Task<bool> ToggleCompletedAsync(string id)
        {
            return await unitOfWork.GetRepository<Tasks, string>().ToggleCompletedAsync(id);
        }
    }
}
