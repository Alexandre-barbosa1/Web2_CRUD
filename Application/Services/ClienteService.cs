using Web2_CRUD.Application.DTOs;
using Web2_CRUD.Application.Exceptions;
using Web2_CRUD.Domain.Entities;
using Web2_CRUD.Domain.Repositories;

namespace Web2_CRUD.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepo;
    private readonly IPedidoRepository _pedidoRepo;

    public ClienteService(IClienteRepository clienteRepo, IPedidoRepository pedidoRepo)
    {
        _clienteRepo = clienteRepo;
        _pedidoRepo = pedidoRepo;
    }

    private static ClienteDto ToDto(Cliente c) => new(c.Id, c.Nome, c.Email);

    public async Task<ClienteDto> CriarAsync(CriarClienteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome)) throw new ArgumentException("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@')) throw new ArgumentException("Email inválido.");

        var cliente = new Cliente { Nome = dto.Nome.Trim(), Email = dto.Email.Trim() };
        await _clienteRepo.CreateAsync(cliente);
        return ToDto(cliente);
    }

    public async Task<List<ClienteDto>> ListarTodosAsync()
        => (await _clienteRepo.ReadAllAsync()).Select(ToDto).ToList();

    public async Task<ClienteDto> BuscarPorIdAsync(int id)
    {
        var cliente = await _clienteRepo.ReadByIdAsync(id)
            ?? throw new NotFoundException("Cliente não encontrado.");
        return ToDto(cliente);
    }

    public async Task<ClienteDto> AtualizarAsync(int id, AtualizarClienteDto dto)
    {
        var cliente = await _clienteRepo.ReadByIdAsync(id)
            ?? throw new NotFoundException("Cliente não encontrado.");

        if (!string.IsNullOrWhiteSpace(dto.Nome)) cliente.Nome = dto.Nome.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            if (!dto.Email.Contains('@')) throw new ArgumentException("Email inválido.");
            cliente.Email = dto.Email.Trim();
        }

        await _clienteRepo.UpdateAsync(cliente);
        return ToDto(cliente);
    }

    public async Task<int> ContarPedidosAsync(int clienteId)
        => (await _pedidoRepo.ReadByClienteIdAsync(clienteId)).Count;

    public async Task<decimal> SomarPedidosAsync(int clienteId)
        => (await _pedidoRepo.ReadByClienteIdAsync(clienteId)).Sum(p => p.Valor);

    // confirmarCascade substitui o Console.ReadLine do console original: o cliente da API
    // decide explicitamente (ex.: query param ?confirmarCascade=true) se quer apagar pedidos junto.
    public async Task ExcluirAsync(int id, bool confirmarCascade)
    {
        if (await _clienteRepo.ReadByIdAsync(id) is null)
            throw new NotFoundException("Cliente não encontrado.");

        var valorTotalPedidos = await SomarPedidosAsync(id);
        var limite = decimal.Parse(Environment.GetEnvironmentVariable("VALOR_NAO_EXCLUSAO") ?? "1000000",
            System.Globalization.CultureInfo.InvariantCulture);
        if (valorTotalPedidos > limite)
        {
            throw new ConflictException(
                $"Não é possível excluir o cliente, pois o valor total dos pedidos ({valorTotalPedidos:C}) excede o limite permitido.");
        }

        var qtdPedidos = await ContarPedidosAsync(id);
        if (qtdPedidos > 0 && !confirmarCascade)
        {
            throw new ConflictException(
                $"Cliente possui {qtdPedidos} pedido(s). Repita a exclusão com confirmarCascade=true para excluir o cliente e seus pedidos (cascade).");
        }

        await _clienteRepo.DeleteAsync(id);
    }
}
