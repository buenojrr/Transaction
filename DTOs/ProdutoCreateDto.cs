using System.ComponentModel.DataAnnotations;

public class ProdutoCreateDto
{
    [Required] // É bom adicionar validações
    public string Nome { get; set; }
    
    [Required]
    public decimal Preco { get; set; }
    
    [Required]
    public int CategoriaId { get; set; } // APENAS A FK!
}