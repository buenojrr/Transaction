using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// Certifique-se de que a API tem acesso às classes Produto e à interface IProdutoRepository
// Ex: using SeuProjeto.Models;
// Ex: using SeuProjeto.Interfaces;

[ApiController]
[Route("api/[controller]")] // Define a rota base como /api/produto
public class ProdutoController : ControllerBase
{
    private readonly IProdutoRepository _repository;

    // Injeção de Dependência: O Controller recebe a interface do Repositório.
    public ProdutoController(IProdutoRepository repository)
    {
        _repository = repository;
    }

    // ----------------------------------------------------------------------
    // 1. GET (READ) - Retorna todos os Produtos
    // Rota: GET /api/produto
    // ----------------------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        // Chama o método do repositório que já usa o .Include(p => p.Categoria)
        // para popular a propriedade de navegação.
        var produtos = await _repository.GetAllAsync();

        string json = JsonSerializer.Serialize(produtos);
        
        // Se a lista estiver vazia, retorna 204 No Content ou 404 Not Found (ambos aceitáveis)
        if (produtos == null || !produtos.Any())
        {
            return NoContent();
        }

        // Retorna 200 OK com os dados
        return Ok(json);
    }
    
    // ----------------------------------------------------------------------
    // 2. GET (READ) - Retorna um Produto específico
    // Rota: GET /api/produto/1
    // ----------------------------------------------------------------------
    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> GetProduto(int id)
    {
        // O repositório também inclui a Categoria aqui.
        var produto = await _repository.GetByIdAsync(id);

        if (produto == null)
        {
            return NotFound($"Produto com ID {id} não encontrado."); // Retorna 404
        }

        return Ok(produto); // Retorna 200 OK
    }

    // ----------------------------------------------------------------------
    // 3. POST (CREATE) - Cria um novo Produto
    // Rota: POST /api/produto
    // ----------------------------------------------------------------------
// ProdutoController.cs

[HttpPost]
public async Task<ActionResult<Produto>> PostProduto(ProdutoCreateDto dto)
{
    // Mapeamento: Converte o DTO simples para a Entidade completa
    var novoProduto = new Produto
    {
        Nome = dto.Nome,
        Preco = dto.Preco,
        CategoriaId = dto.CategoriaId // Passando APENAS a FK
        // Não precisamos definir a propriedade de navegação 'Categoria'
    };

        var produtoCriado = await _repository.AddAsync(novoProduto);

        var produtoCriadoComCategoria = await _repository.GetByIdAsync(novoProduto.ProdutoId);

    // Retorna 201 Created. O EF Core já terá populado o produtoCriado.ProdutoId
    return CreatedAtAction(nameof(GetProduto), new { id = produtoCriado.ProdutoId }, produtoCriadoComCategoria);
}
    
    // ----------------------------------------------------------------------
    // 4. PUT (UPDATE) - Atualiza um Produto
    // Rota: PUT /api/produto/1
    // ----------------------------------------------------------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> PutProduto(int id, Produto produto)
    {
        if (id != produto.ProdutoId)
        {
            return BadRequest("O ID do produto no corpo da requisição deve ser igual ao ID da URL."); // Retorna 400
        }

        try
        {
            var produtoAtualizado = await _repository.UpdateAsync(produto);
            // Se o repositório retornar null, o produto não existia
            if (produtoAtualizado == null) return NotFound(); 
        }
        catch (DbUpdateConcurrencyException) // Exceção comum em updates no EF Core
        {
            if (await _repository.GetByIdAsync(id) == null)
            {
                return NotFound();
            }
            throw;
        }

        return NoContent(); // Retorna 204 No Content (sucesso, mas sem corpo)
    }

    // ----------------------------------------------------------------------
    // 5. DELETE (DELETE) - Deleta um Produto
    // Rota: DELETE /api/produto/1
    // ----------------------------------------------------------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var result = await _repository.DeleteAsync(id);

        if (!result)
        {
            return NotFound(); // Retorna 404
        }

        return NoContent(); // Retorna 204 No Content (sucesso)
    }
}