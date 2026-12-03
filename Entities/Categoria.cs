namespace aspnet_mvc_crud.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Descricao { get; set; }
    public List<Produto> Produtos { get; set; }

    public Categoria()
    {
    }

    public override string ToString() => $"Categoria #{Id:00} - {Descricao}";
}
