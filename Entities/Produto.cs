using aspnet_mvc_crud.Entities.Enums;

namespace aspnet_mvc_crud.Entities;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Sku { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public Status Status { get; set; }
    public Categoria Categoria { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }

    public Produto()
    {
    }

    public override string ToString() => $"Produto #{Id:00} - {Nome}";
}
