using BusinessLayerPerfume;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService=categoryService;
        }

        [HttpGet("All", Name = "GetAllCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAll()
        {
            return Ok(await _categoryService.GetAll());
        }

        [HttpGet("{id}", Name = "GetCategoryById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDTO>> GetById(int id)
        {
            if(id < 1)
            {
                return BadRequest($"Not Accept Id =  {id} ..");
            }
            var category=await _categoryService.GetById(id);

            if(category == null)
            {
                return NotFound($"Category with  id = {id}  not found ..");
            }

            return Ok(category);
        }

        [HttpGet("by-name/{Name}", Name = "GetCategoryByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDTO>> GetByName(string Name)
        {
            if (string.IsNullOrEmpty(Name))
            {
                return BadRequest($"Not Accept Name =  {Name} ..");
            }
            var category = await _categoryService.Find(Name);

            if (category == null)
            {
                return NotFound($"Category with  Name = {Name}  not found ..");
            }

            return Ok(category);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<CategoryDTO>> AddNewCategory(CategoryDTO category)
        {
            if(category == null || string.IsNullOrEmpty(category.Name))
            {
                return BadRequest("Not Accepted Category");
            }

            return Ok(await _categoryService.Add(category.Name));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoryDTO>> Update(CategoryDTO category)
        {
            var categoryDTO=await _categoryService.Update(category.CategoryId, category.Name);

            if( categoryDTO == null)
            {
                return BadRequest($"Not Accepted Category with id = {category.CategoryId}");
            }

            return Ok(categoryDTO);
        }


        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult> Delete(int id)
        {
            if(id < 1)
            {
                return NotFound($"Not Accepted id = {id}...");
            }

            if (await _categoryService.Delete(id))
            {
               return Ok($"Category with id = {id} deleted succesfully");
            }
            else 
            {
               return  BadRequest($"Category with id = {id} Failed to delete it");
            }

        }






    }
}
