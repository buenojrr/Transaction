
public class TransactionService
{
    private readonly TransactionRepository _repository;

    public TransactionService()
    {
        _repository = new TransactionRepository();
    }

    public IEnumerable<Transaction> GetAllTransactions()
    {
        return _repository.GetAll();
    }

    // Pede uma transação e talvez aplique uma regra de negócio no futuro.
    public Transaction GetTransactionById(Guid id)
    {
        // Exemplo de regra de negócio futura: verificar se o usuário tem permissão para ver esta transação.
        return _repository.GetById(id);
    }
}