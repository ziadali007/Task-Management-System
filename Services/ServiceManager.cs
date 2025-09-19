using AutoMapper;
using Domain.Contracts;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager(IMapper mapper,IUnitOfWork unitOfWork) : IServiceManager
    {
        public ICategoryService CategoryService { get; } = new CategoryService(mapper, unitOfWork);

        public ITaskService TaskService { get; } = new TaskService(mapper, unitOfWork);
    }
}
