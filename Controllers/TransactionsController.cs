using Microsoft.AspNetCore.Mvc;
using TransactionApi.Models;
using TransactionApi.Services;

namespace TransactionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _service;

        public TransactionsController(ITransactionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetAllTransactions()
        {
            var transactions = await _service.GetAllTransactionsAsync();
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransactionById(Guid id)
        {
            var transaction = await _service.GetTransactionByIdAsync(id);

            if (transaction == null)
            {
                return NotFound();  
            }

            return Ok(transaction);  
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] Transaction transaction)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdTransaction = await _service.CreateTransactionAsync(transaction);

            return CreatedAtAction(nameof(GetAllTransactions), new { id = createdTransaction.Id }, createdTransaction);
        }
    }
}