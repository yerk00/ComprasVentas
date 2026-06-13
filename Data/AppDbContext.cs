using System;
using Microsoft.EntityFrameworkCore;

namespace ComprasVentas;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias { get; set; }

    public DbSet<Producto> Productos { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración adicional del modelo (si es necesario)
        modelBuilder.Entity<Categoria>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            e.Property(c => c.Descripcion).HasMaxLength(200);
        });

        modelBuilder.Entity<Producto>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            e.Property(p => p.Descripcion).HasMaxLength(200);
            e.Property(p => p.UnidadMedida).HasMaxLength(50);
            e.Property(p => p.Marca).HasMaxLength(100);
            e.Property(p => p.PrecioVentaActual).HasPrecision(18, 2);
            e.HasOne(p=>p.Categoria);
        });
    }


}
