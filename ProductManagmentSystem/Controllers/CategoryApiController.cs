using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryApiController : ControllerBase
    {
        private ICategoryRepository _categoryRepository;
        public CategoryApiController(ICategoryRepository categoryRepository)
        {
            this._categoryRepository = categoryRepository;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categoryRepository.GetCategories());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _categoryRepository.GetCategoryById(id);
            if (category is null)
                return NotFound();
            return Ok(category);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _categoryRepository.AddCategory(category);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetCategoryById(id);
            if (category is null)
                return NotFound();

            _categoryRepository.DeleteCategory(category);
            return GetAll();
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(Category category)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingCategory = _categoryRepository.GetCategoryById(category.Id);
            if (existingCategory is null)
            {
                return NotFound();
            }

            _categoryRepository.UpdateCategory(category);
            return Ok();
        }
    }
}
