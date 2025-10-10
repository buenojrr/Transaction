// Interfaces/IProdutoRepository.cs

public interface IProdutoRepository
{
    // READ (GET) - Onde usaremos as propriedades de navegação
    Task<IEnumerable<ProdutoReadDto>> GetAllAsync();
    Task<ProdutoReadDto> GetByIdAsync(int id);
    
    // CREATE (POST)
    Task<Produto> AddAsync(Produto produto);
    
    // DELETE (DELETE)
    Task<bool> DeleteAsync(int id);
    
    // UPDATE (PUT/PATCH)
    Task<Produto> UpdateAsync(Produto produto);
}