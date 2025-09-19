using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared;
namespace Services.MappingProfiles
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<Tasks,DisplayTaskResultDto>()
                .ForMember(d=>d.ImageUrl,o=>o.MapFrom(s=>$"https://localhost:7174/{s.Image_Url}"));
            CreateMap<AddTaskDto, Tasks>().ReverseMap()
                     .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category_Id))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()));

            CreateMap<AddTaskDto, Tasks>().ForMember(dest => dest.Category_Id, opt => opt.MapFrom(src => src.CategoryId));
            CreateMap<Tasks, TaskResultDto>();
            

        }
    }
}
