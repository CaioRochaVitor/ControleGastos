using ControleGastos.Interfaces.Applications;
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
                var Transactions = await _applicationTransaction.GetAllTransactions();
                return Ok(Transactions);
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
    }
}