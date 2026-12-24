using Microsoft.EntityFrameworkCore;
using Web2_CRUD.Application.Repositories;
using Web2_CRUD.Domain.Entities;

namespace Web2_CRUD.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _db;
    public ClienteRepository(AppDbContext db) => _db = db;

    public async Task CreateAsync(Cliente cliente)
    {
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Cliente>> ReadAllAsync()
        => await _db.Clientes.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public async Task<Cliente?> ReadByIdAsync(int id)
        => await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id);

    public async Task UpdateAsync(Cliente cliente)
    {
        _db.Clientes.Update(cliente);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente is null) return;
        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync();
    }
}
