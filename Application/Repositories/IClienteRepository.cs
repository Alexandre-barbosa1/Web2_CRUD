using Web2_CRUD.Domain.Entities;

namespace Web2_CRUD.Application.Repositories;

public interface IClienteRepository
{
    Task CreateAsync(Cliente cliente);
    Task<List<Cliente>> ReadAllAsync();
    Task<Cliente?> ReadByIdAsync(int id);
    Task UpdateAsync(Cliente cliente);
    Task DeleteAsync(int id);
}
