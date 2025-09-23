

using TransactionApi.Models;

namespace TransactionApi.Services
{
    public interface ITransactionService
    {
        Task<Transaction> CreateTransactionAsync(Transaction data);
        Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
        Task<Transaction> GetTransactionByIdAsync(Guid id);
    }
}