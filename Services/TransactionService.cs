using TransactionApi.Models;
using TransactionApi.Repositories;

namespace TransactionApi.Services  
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction data)
        {

            await _repository.AddAsync(data);
            await _repository.SaveChangesAsync();  
            return data;
        }

        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Transaction> GetTransactionByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        
        }
    }
}