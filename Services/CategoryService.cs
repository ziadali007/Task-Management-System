using AutoMapper;
using Domain.Contracts;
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
    public class CategoryService(IMapper mapper,IUnitOfWork unitOfWork) : ICategoryService
    {
     
        public async Task<IEnumerable<CategoryResultDto>> GetAllCategoriesAsync()
        {
            var categories = await unitOfWork.GetRepository<Categories,int>().GetAllAsync();
            var result= mapper.Map<IEnumerable<CategoryResultDto>>(categories);
            return result;
        }

        public async Task CreateCategoryAsync(AddCategoryDto dto)
        {
            var category=mapper.Map<Categories>(dto);
            await unitOfWork.GetRepository<Categories,int>().AddAsync(category);
            var result = await unitOfWork.SaveChangesAsync();
            if (result == 0) throw new Exception("Failed to create category");
        }
    }
}
