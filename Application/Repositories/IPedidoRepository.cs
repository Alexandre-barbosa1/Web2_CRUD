using Web2_CRUD.Domain.Entities;

namespace Web2_CRUD.Application.Repositories;

public interface IPedidoRepository
{
    Task CreateAsync(Pedido pedido);
    Task<List<Pedido>> ReadAllAsync();
    Task<Pedido?> ReadByIdAsync(int id);
    Task<List<Pedido>> ReadByClienteIdAsync(int clienteId);
    Task UpdateAsync(Pedido pedido);
    Task DeleteAsync(int id);
}
