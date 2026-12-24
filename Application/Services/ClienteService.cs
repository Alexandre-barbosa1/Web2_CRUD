using Web2_CRUD.Application.DTOs;
using Web2_CRUD.Application.Repositories;
using Web2_CRUD.Domain.Entities;
using Web2_CRUD.Domain.Exceptions;
using Web2_CRUD.Domain.Services;

namespace Web2_CRUD.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepo;
    private readonly IPedidoRepository _pedidoRepo;
    private readonly ClienteExclusaoDomainService _exclusaoDomainService;

    public ClienteService(IClienteRepository clienteRepo, IPedidoRepository pedidoRepo,
        ClienteExclusaoDomainService exclusaoDomainService)
    {
        _clienteRepo = clienteRepo;
        _pedidoRepo = pedidoRepo;
        _exclusaoDomainService = exclusaoDomainService;
    }

    private static ClienteDto ToDto(Cliente c) => new(c.Id, c.Nome, c.Email);

    public async Task<ClienteDto> CriarAsync(CriarClienteDto dto)
    {
        var cliente = Cliente.Criar(dto.Nome, dto.Email);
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

        if (!string.IsNullOrWhiteSpace(dto.Nome)) cliente.AtualizarNome(dto.Nome);
        if (!string.IsNullOrWhiteSpace(dto.Email)) cliente.AtualizarEmail(dto.Email);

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
        var qtdPedidos = await ContarPedidosAsync(id);
        var limite = decimal.Parse(Environment.GetEnvironmentVariable("VALOR_NAO_EXCLUSAO") ?? "1000000",
            System.Globalization.CultureInfo.InvariantCulture);

        _exclusaoDomainService.ValidarExclusao(valorTotalPedidos, limite, qtdPedidos, confirmarCascade);

        await _clienteRepo.DeleteAsync(id);
    }
}
