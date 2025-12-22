using ControleGastos.Application;
using ControleGastos.Interfaces.Applications;
using ControleGastos.Objects.DTO.Category;
using ControleGastos.Objects.DTO.Finality;
using ControleGastos.Objects.Enum;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController(IApplicationCategory applicationCategory) : ControllerBase
    {
        private readonly IApplicationCategory _applicationCategory = applicationCategory;

        [HttpGet]
        public async Task<ActionResult<List<CategoryGetDTO>>> GetAll()
        {
            try
            {
                var categorys = await _applicationCategory.GetAllCategorys();
                return Ok(categorys);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CategoryGetDTO>> GetById(long id)
        {
            try
            {
                var category = await _applicationCategory.GetCategoryByIdAsync(id);
                return Ok(category);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CategoryCreateDTO category)
        {
            try
            {
                await _applicationCategory.AddCategoryAsync(category);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CategoryUpdateDTO category)
        {
            try
            {
                await _applicationCategory.UpdateCategoryAsync(category);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("by-finality/{finality}")]
        public async Task<ActionResult<List<CategoryGetDTO>>> GetByType(EnumFinality finality)
        {
            try
            {
                var categorys = await _applicationCategory.GetCategorysByFinality(finality);
                return Ok(categorys);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("finalities")]
        public async Task<ActionResult<List<FinalityGetDTO>>> GetFinalitiesForTransaction()
        {
            try
            {
                var finalities = await _applicationCategory.GetFinalities();
                return Ok(finalities);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}