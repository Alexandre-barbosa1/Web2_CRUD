namespace Web2_CRUD.Domain.Entities;

public class Cliente
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public List<Pedido> Pedidos { get; private set; } = new();

    public Cliente() { } // EF Core

    public static Cliente Criar(string nome, string email)
    {
        var cliente = new Cliente();
        cliente.AtualizarNome(nome);
        cliente.AtualizarEmail(email);
        return cliente;
    }

    public void AtualizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.");
        Nome = nome.Trim();
    }

    public void AtualizarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) throw new ArgumentException("Email inválido.");
        Email = email.Trim();
    }
}
