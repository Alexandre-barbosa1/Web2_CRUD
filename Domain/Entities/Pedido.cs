namespace Web2_CRUD.Domain.Entities;

public class Pedido
{
    public int Id { get; private set; }
    public string Produto { get; private set; } = string.Empty;
    public decimal Valor { get; private set; }
    public int ClienteId { get; private set; }
    public Cliente? Cliente { get; private set; }

    public Pedido() { } // EF Core

    public static Pedido Criar(string produto, decimal valor, int clienteId)
    {
        var pedido = new Pedido();
        pedido.AtualizarProduto(produto);
        pedido.AtualizarValor(valor);
        pedido.ClienteId = clienteId;
        return pedido;
    }

    public void AtualizarProduto(string produto)
    {
        if (string.IsNullOrWhiteSpace(produto)) throw new ArgumentException("Produto é obrigatório.");
        Produto = produto.Trim();
    }

    public void AtualizarValor(decimal valor)
    {
        if (valor <= 0) throw new ArgumentException("Valor deve ser maior que zero.");
        Valor = valor;
    }

    public void AtualizarCliente(int clienteId)
    {
        ClienteId = clienteId;
    }
}
