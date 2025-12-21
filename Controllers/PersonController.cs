using ControleGastos.Interfaces.Applications;
using ControleGastos.Objects.DTO.Person;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController(IApplicationPerson applicationPerson) : ControllerBase
    {
        private readonly IApplicationPerson _applicationPerson = applicationPerson;

        [HttpGet]
        public async Task<ActionResult<List<PersonGetDTO>>> GetAll()
        {
            try
            {
                var people = await _applicationPerson.GetAllPeople();
                return Ok(people);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:long}")] 
        public async Task<ActionResult<PersonGetDTO>> GetById(long id)
        {
            try
            {
                var person =  await _applicationPerson.GetPersonByIdAsync(id);
                return Ok(person);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PersonCreateDTO person)
        {
            try
            {
                await _applicationPerson.AddPersonAsync(person);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] PersonUpdateDTO person)
        {
            try
            {
                await _applicationPerson.UpdatePersonAsync(person);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                await _applicationPerson.DeletePersonAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}