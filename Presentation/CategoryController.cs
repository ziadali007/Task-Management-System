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
    public class CategoryController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await serviceManager.CategoryService.GetAllCategoriesAsync();
            if(categories is null) throw new NotFoundException("Categories not found");
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] AddCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await serviceManager.CategoryService.CreateCategoryAsync(dto);
            return Ok(dto);
        }
    }
}
