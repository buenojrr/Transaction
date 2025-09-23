using Microsoft.EntityFrameworkCore;
using TransactionApi.Models; // Certifique-se que o namespace do seu modelo está correto

namespace TransactionApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Esta linha diz ao EF Core que você tem uma tabela "Transactions"
        // que será baseada na sua classe "Transaction"
        public DbSet<Transaction> Transactions { get; set; }
    }
}