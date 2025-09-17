
public class TransactionRepository
{
    private readonly string _filePath = "transactions.csv";

    public IEnumerable<Transaction> GetAll()
    {
        // TODO: Implementar a leitura real do arquivo CSV.
        return new List<Transaction>
        {
            new Transaction { Id = Guid.NewGuid(), Date = DateTime.Now.AddDays(-1), Amount = 150.75m, Description = "Compra no Supermercado", Type = "D" },
            new Transaction { Id = Guid.NewGuid(), Date = DateTime.Now, Amount = 1200.00m, Description = "Pagamento Salário", Type = "C" },
            new Transaction { Id = Guid.NewGuid(), Date = DateTime.Now.AddHours(-2), Amount = 45.50m, Description = "Lanche", Type = "D" }
        };
    }

    public Transaction GetById(Guid id)
    {
        // TODO: Implementar a busca por um ID específico no arquivo.
        var allTransactions = GetAll();
        return allTransactions.FirstOrDefault(t => t.Id == id);
    }
}