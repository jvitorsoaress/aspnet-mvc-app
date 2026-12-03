namespace aspnet_mvc_crud.Models;

public class CategoriaModel
{
    public int Id { get; set; }
    public string Descricao { get; set; }
    public List<ProdutoModel> Produtos { get; set; }
}
