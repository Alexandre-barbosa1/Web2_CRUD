namespace Web2_CRUD.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }
    public string Produto { get; set; } = string.Empty;
    public decimal Valor { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
}
