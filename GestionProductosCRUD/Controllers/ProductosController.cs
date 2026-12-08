using GestionProductosCRUD.Models;
using GestionProductosCRUD.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GestionProductosCRUD.Controllers
{
    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ProductosController : Controller 
     {
        private readonly IProductoRepository _repo;

        public ProductosController(IProductoRepository repo)
        {
            _repo = repo;
        }
        
        public async Task<IActionResult> Index(string? busqueda, string? categoria, string? orden, bool soloCritico = false)
        {
            ViewBag.Busqueda = busqueda;
            ViewBag.Categoria = categoria;
            ViewBag.Orden = orden;
            ViewBag.SoloCritico = soloCritico;
            ViewBag.Categorias = await _repo.ObtenerCategoriasAsync();

            var productos = await _repo.FiltrarAsync(busqueda, categoria, orden, soloCritico);
            return View(productos);
        }
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id <= 0)
            {
                TempData["Error"] = "Debe indicar un producto válido para ver su detalle.";
                return RedirectToAction(nameof(Index));
            }

            var producto = await _repo.ObtenerPorIdAsync(id.Value);
            if (producto == null)
            {
                TempData["Error"] = "El producto solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (await _repo.ExisteNombreAsync(producto.Nombre))
            {
                ModelState.AddModelError("Nombre", "Ya existe un producto con ese nombre.");
            }

            if (!ModelState.IsValid) return View(producto);

            producto.FechaRegistro = DateTime.Now;
            await _repo.CrearAsync(producto);
            TempData["Exito"] = "Producto creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _repo.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return BadRequest();

            if (await _repo.ExisteNombreAsync(producto.Nombre, id))
            {
                ModelState.AddModelError("Nombre", "Ya existe otro producto con ese nombre.");
            }

            if (!ModelState.IsValid) return View(producto);

            await _repo.ActualizarAsync(producto);
            TempData["Exito"] = "Producto actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _repo.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.EliminarAsync(id);
            TempData["Exito"] = "Producto eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}