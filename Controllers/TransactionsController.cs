using Microsoft.AspNetCore.Mvc;

[ApiController] // Define que esta classe é um Controller de API
[Route("[controller]")] // Define a rota. Para acessar, será http://.../transactions
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _service;

    public TransactionsController()
    {
        _service = new TransactionService(); // Simplificado
    }

    // Este método responde a uma requisição GET em /transactions
    [HttpGet]
    public ActionResult<IEnumerable<Transaction>> GetAll()
    {
        var transactions = _service.GetAllTransactions();
        return Ok(transactions); // Retorna status 200 OK com a lista de transações
    }

    // Este método responde a uma requisição GET em /transactions/{id}
    [HttpGet("{id}")]
    public ActionResult<Transaction> GetById(Guid id)
    {
        var transaction = _service.GetTransactionById(id);
        if (transaction == null)
        {
            return NotFound(); // Retorna 404 Not Found se não encontrar
        }
        return Ok(transaction); // Retorna 200 OK com a transação encontrada
    }
}