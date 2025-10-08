public class Produto
{
    public int ProdutoId { get; set; } // Chave Primária (PK)
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    // **CHAVE ESTRANGEIRA (FK)**
    // Coluna no banco de dados que armazena o ID da Categoria.
    public int CategoriaId { get; set; } 

    // **PROPRIEDADE DE NAVEGAÇÃO DE REFERÊNCIA**
    // Representa o lado 'Um'. Permite acessar o objeto Categoria completo.
    public Categoria Categoria { get; set; }
}