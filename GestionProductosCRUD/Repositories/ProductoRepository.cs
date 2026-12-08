using GestionProductosCRUD.Data;
using GestionProductosCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionProductosCRUD.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos.OrderByDescending(p => p.Id).ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos.FindAsync(id);
        }

        public async Task CrearAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<Producto>> BuscarAsync(string texto)
        {
            var filtro = texto.Trim().ToLower();
            return await _context.Productos
                .Where(p => p.Nombre.ToLower().Contains(filtro) || p.Categoria.ToLower().Contains(filtro))
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
        {
            var limpio = nombre.Trim().ToLower();
            return await _context.Productos.AnyAsync(p =>
                p.Nombre.ToLower() == limpio && (!excluirId.HasValue || p.Id != excluirId.Value));
        }
    }
}