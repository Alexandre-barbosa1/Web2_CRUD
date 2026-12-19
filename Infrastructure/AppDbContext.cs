using Microsoft.EntityFrameworkCore;
using Web2_CRUD.Domain.Entities;

namespace Web2_CRUD.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Cliente");
            e.Property(c => c.Nome).IsRequired();
            e.Property(c => c.Email).IsRequired();
        });

        modelBuilder.Entity<Pedido>(e =>
        {
            e.ToTable("Pedido");
            e.Property(p => p.Produto).IsRequired();
            e.Property(p => p.Valor).HasColumnType("numeric(12,2)");

            e.HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
