
using TransactionApi.Models;

namespace TransactionApi.Repositories
{
    public interface ITransactionRepository
    {
        Task<Transaction> GetByIdAsync(Guid id);
        Task<IEnumerable<Transaction>> GetAllAsync();
        Task AddAsync(Transaction transaction);
        void Update(Transaction transaction); // Update geralmente não é assíncrono no EF
        Task DeleteAsync(int id);
        Task<bool> SaveChangesAsync(); // Para persistir as mudanças no banco
    }
}