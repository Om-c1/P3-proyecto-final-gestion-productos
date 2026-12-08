using GestionProductosCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionProductosCRUD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Laptop Dell Inspiron", Categoria = "Tecnología", Precio = 42500.00m, Stock = 8, FechaRegistro = new DateTime(2026, 11, 1) },
                new Producto { Id = 2, Nombre = "Mouse Inalámbrico Logitech", Categoria = "Accesorios", Precio = 1450.00m, Stock = 25, FechaRegistro = new DateTime(2026, 11, 5) },
                new Producto { Id = 3, Nombre = "Monitor Samsung 24 pulgadas", Categoria = "Tecnología", Precio = 9800.00m, Stock = 12, FechaRegistro = new DateTime(2026, 11, 10) }
            );
        }
    }
}