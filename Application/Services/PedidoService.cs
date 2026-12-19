using Web2_CRUD.Application.DTOs;
using Web2_CRUD.Application.Exceptions;
using Web2_CRUD.Domain.Entities;
using Web2_CRUD.Domain.Repositories;

namespace Web2_CRUD.Application.Services;

public class PedidoService
{
    private readonly IPedidoRepository _pedidoRepo;
    private readonly IClienteRepository _clienteRepo;

    public PedidoService(IPedidoRepository pedidoRepo, IClienteRepository clienteRepo)
    {
        _pedidoRepo = pedidoRepo;
        _clienteRepo = clienteRepo;
    }

    private static PedidoDto ToDto(Pedido p) => new(p.Id, p.Produto, p.Valor, p.ClienteId, p.Cliente?.Nome);

    public async Task<PedidoDto> CriarAsync(CriarPedidoDto dto)
    {
        if (await _clienteRepo.ReadByIdAsync(dto.ClienteId) is null)
            throw new ArgumentException($"Cliente com Id {dto.ClienteId} não encontrado.");
        if (string.IsNullOrWhiteSpace(dto.Produto)) throw new ArgumentException("Produto é obrigatório.");
        if (dto.Valor <= 0) throw new ArgumentException("Valor deve ser maior que zero.");

        var pedido = new Pedido { Produto = dto.Produto.Trim(), Valor = dto.Valor, ClienteId = dto.ClienteId };
        await _pedidoRepo.CreateAsync(pedido);
        return await BuscarPorIdAsync(pedido.Id);
    }

    public async Task<List<PedidoDto>> ListarTodosAsync()
        => (await _pedidoRepo.ReadAllAsync()).Select(ToDto).ToList();

    public async Task<PedidoDto> BuscarPorIdAsync(int id)
    {
        var pedido = await _pedidoRepo.ReadByIdAsync(id)
            ?? throw new NotFoundException("Pedido não encontrado.");
        return ToDto(pedido);
    }

    public async Task<List<PedidoDto>> BuscarPorClienteIdAsync(int clienteId)
    {
        if (await _clienteRepo.ReadByIdAsync(clienteId) is null)
            throw new ArgumentException($"Cliente com Id {clienteId} não encontrado.");
        return (await _pedidoRepo.ReadByClienteIdAsync(clienteId)).Select(ToDto).ToList();
    }

    public async Task<PedidoDto> AtualizarAsync(int id, AtualizarPedidoDto dto)
    {
        var pedido = await _pedidoRepo.ReadByIdAsync(id)
            ?? throw new NotFoundException("Pedido não encontrado.");

        if (!string.IsNullOrWhiteSpace(dto.Produto)) pedido.Produto = dto.Produto.Trim();
        if (dto.Valor.HasValue)
        {
            if (dto.Valor.Value <= 0) throw new ArgumentException("Valor deve ser maior que zero.");
            pedido.Valor = dto.Valor.Value;
        }
        if (dto.ClienteId.HasValue)
        {
            if (await _clienteRepo.ReadByIdAsync(dto.ClienteId.Value) is null)
                throw new ArgumentException($"Cliente com Id {dto.ClienteId.Value} não encontrado.");
            pedido.ClienteId = dto.ClienteId.Value;
        }

        await _pedidoRepo.UpdateAsync(pedido);
        return await BuscarPorIdAsync(id);
    }

    public async Task ExcluirAsync(int id)
    {
        if (await _pedidoRepo.ReadByIdAsync(id) is null)
            throw new NotFoundException("Pedido não encontrado.");
        await _pedidoRepo.DeleteAsync(id);
    }
}
