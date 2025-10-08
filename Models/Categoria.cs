public class Categoria
{
    public int CategoriaId { get; set; } // Chave Primária (PK)
    public string Nome { get; set; }

    // **PROPRIEDADE DE NAVEGAÇÃO DE COLEÇÃO**
    // Representa o lado 'Muitos'. Permite acessar todos os Produtos nesta Categoria.
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>(); 
}