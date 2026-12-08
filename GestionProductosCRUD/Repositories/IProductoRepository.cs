using GestionProductosCRUD.Models;

namespace GestionProductosCRUD.Repositories
{
    public interface IProductoRepository
    {
        Task<List<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task EliminarAsync(int id);
        Task<List<Producto>> BuscarAsync(string texto);
        Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
        Task<List<string>> ObtenerCategoriasAsync();
        Task<List<Producto>> FiltrarAsync(string? busqueda, string? categoria, string? orden, bool soloCritico = false);
    }
    
}