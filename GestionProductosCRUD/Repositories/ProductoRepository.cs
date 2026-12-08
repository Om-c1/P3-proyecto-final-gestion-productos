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

        public async Task<List<string>> ObtenerCategoriasAsync()
        {
            return await _context.Productos
                .Select(p => p.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }
        
        public async Task<List<Producto>> FiltrarAsync(string? busqueda, string? categoria, string? orden, bool soloCritico = false)
        {
            var query = _context.Productos.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var filtro = busqueda.Trim().ToLower();
                query = query.Where(p =>
                    p.Nombre.ToLower().Contains(filtro) ||
                    p.Categoria.ToLower().Contains(filtro));
            }

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                var catLimpia = categoria.Trim();
                query = query.Where(p => p.Categoria == catLimpia);
            }

            if (soloCritico)
            {
                query = query.Where(p => p.Stock <= 5);
            }

            // Se ejecuta primero la consulta y se ordena en memoria para evitar
            // la limitación de SQLite al ordenar columnas de tipo decimal.
            var lista = await query.ToListAsync();

            return orden switch
            {
                "precio_asc" => lista.OrderBy(p => p.Precio).ThenByDescending(p => p.Id).ToList(),
                "precio_desc" => lista.OrderByDescending(p => p.Precio).ThenByDescending(p => p.Id).ToList(),
                "stock_asc" => lista.OrderBy(p => p.Stock).ThenByDescending(p => p.Id).ToList(),
                "stock_desc" => lista.OrderByDescending(p => p.Stock).ThenByDescending(p => p.Id).ToList(),
                "nombre_asc" => lista.OrderBy(p => p.Nombre).ThenByDescending(p => p.Id).ToList(),
                _ => lista.OrderByDescending(p => p.Id).ToList()
            };
        }
    }
}