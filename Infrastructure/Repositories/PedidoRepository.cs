using Microsoft.EntityFrameworkCore;
using Web2_CRUD.Application.Repositories;
using Web2_CRUD.Domain.Entities;

namespace Web2_CRUD.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _db;
    public PedidoRepository(AppDbContext db) => _db = db;

    public async Task CreateAsync(Pedido pedido)
    {
        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Pedido>> ReadAllAsync()
        => await _db.Pedidos.AsNoTracking().Include(p => p.Cliente).OrderBy(p => p.Id).ToListAsync();

    public async Task<Pedido?> ReadByIdAsync(int id)
        => await _db.Pedidos.Include(p => p.Cliente).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Pedido>> ReadByClienteIdAsync(int clienteId)
        => await _db.Pedidos.AsNoTracking().Include(p => p.Cliente)
            .Where(p => p.ClienteId == clienteId).OrderBy(p => p.Id).ToListAsync();

    public async Task UpdateAsync(Pedido pedido)
    {
        _db.Pedidos.Update(pedido);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var pedido = await _db.Pedidos.FindAsync(id);
        if (pedido is null) return;
        _db.Pedidos.Remove(pedido);
        await _db.SaveChangesAsync();
    }
}
