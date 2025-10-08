public class ProdutoReadDto
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    // Propriedades do Relacionamento (Apenas as informações de que você precisa)
    public int CategoriaId { get; set; }
    public string NomeCategoria { get; set; } // Adiciona o nome da categoria diretamente
}