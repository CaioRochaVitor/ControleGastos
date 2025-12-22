using ControleGastos.Interfaces.Applications;
using ControleGastos.Objects.DTO.Report;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController(IApplicationReport applicationReport) : ControllerBase
    {
        private readonly IApplicationReport _applicationReport = applicationReport;

        [HttpGet("by-person")]
        public async Task<ActionResult<List<GetTotalTransactionsByPersonDTO>>> GetTotalTransactionsByPerson()
        {
            try
            {
                var total = await _applicationReport.GetTotalTransactionsByPerson();
                return Ok(total);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("by-category")]
        public async Task<ActionResult<List<GetTotalTransactionsByCategoryDTO>>> GetTotalTransactionsByCategory()
        {
            try
            {
                var total = await _applicationReport.GetTotalTransactionsByCategory();
                return Ok(total);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}