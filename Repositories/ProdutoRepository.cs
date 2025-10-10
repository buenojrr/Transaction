// Repositories/ProdutoRepository.cs

using Microsoft.EntityFrameworkCore;
using TransactionApi.Data;

public class ProdutoRepository : IProdutoRepository
{
    private readonly ApplicationDbContext _context;

    public ProdutoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // CREATE (POST)
    public async Task<Produto> AddAsync(Produto produto)
    {
        // Ao adicionar, o EF usa o Produto.CategoriaId (FK) para criar o vínculo.
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }
    
    // READ (GET - Todos)
public async Task<IEnumerable<ProdutoReadDto>> GetAllAsync()
{
    // Usamos o Select para mapear a Entidade para o DTO
    return await _context.Produtos
        .Include(p => p.Categoria)
        .Select(p => new ProdutoReadDto
        {
            ProdutoId = p.ProdutoId,
            Nome = p.Nome,
            Preco = p.Preco,
            CategoriaId = p.CategoriaId,
            // Acessando a propriedade de navegação para obter o dado escalar!
            NomeCategoria = p.Categoria.Nome 
        })
        .AsNoTracking()
        .ToListAsync();
}

    // READ (GET - Por ID)
    public async Task<ProdutoReadDto> GetByIdAsync(int id)
    {
        return await _context.Produtos
            .Include(p => p.Categoria) 
            .Select(p => new ProdutoReadDto
             {
                ProdutoId = p.ProdutoId,
                Nome = p.Nome,
                Preco = p.Preco,
                CategoriaId = p.CategoriaId,
                NomeCategoria = p.Categoria.Nome 
        }).AsNoTracking()
          .FirstAsync(p => p.ProdutoId == id);
    }
    
    // DELETE (DELETE)
    public async Task<bool> DeleteAsync(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return false;

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return true;
    }
    
    // UPDATE (PUT/PATCH)
    public async Task<Produto> UpdateAsync(Produto produto)
    {
        // O EF rastreia o objeto e salva as mudanças, incluindo a mudança no CategoriaId (se houver).
        _context.Entry(produto).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return produto;
    }
}