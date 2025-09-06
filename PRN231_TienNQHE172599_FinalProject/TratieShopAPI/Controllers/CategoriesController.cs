using AutoMapper;
using BusinessObject.DTO.Category;
using BusinessObject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Categories;
using Repositories.Categories;

namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _repository = new CategoryRepository();

        public CategoriesController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CategoryViewModel>>> GetCategorys()
        {
            var Categorys = await _repository.GetCategoriesAsync();
            return Ok(Categorys);
        }



        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Category>> GetCategoryById(int id)
        {
            var Category = await _repository.GetCategoryByIdAsync(id);
            if (Category == null) return NotFound();
            return Ok(Category);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostCategory(CreateCategoryRequest request)
        {
            var createCategory = _mapper.Map<Category>(request);
            await _repository.SaveCategoryAsync(createCategory);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var Category = await _repository.GetCategoryByIdAsync(id);
            if (Category == null) return NotFound();
            await _repository.DeleteCategoryAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryRequest request)
        {
            var existingCategory = await _repository.GetCategoryByIdAsync(id);
            if (existingCategory == null) return NotFound();

            var updateCategory = _mapper.Map<Category>(request);
            await _repository.UpdateCategoryAsync(updateCategory);
            return NoContent();
        }
    }
}
