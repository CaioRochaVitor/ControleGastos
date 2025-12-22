using ControleGastos.Interfaces.Applications;
using ControleGastos.Objects.DTO.Finality;
using ControleGastos.Objects.DTO.Transaction;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController(IApplicationTransaction applicationTransaction) : ControllerBase
    {
        private readonly IApplicationTransaction _applicationTransaction = applicationTransaction;

        [HttpGet]
        public async Task<ActionResult<List<TransactionGetDTO>>> GetAll()
        {
            try
            {
                var transactions = await _applicationTransaction.GetAllTransactions();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TransactionCreateDTO Transaction)
        {
            try
            {
                await _applicationTransaction.AddTransactionAsync(Transaction);
                return Created();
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
                var finalities = await _applicationTransaction.GetFinalitiesForTransaction();
                return Ok(finalities);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}