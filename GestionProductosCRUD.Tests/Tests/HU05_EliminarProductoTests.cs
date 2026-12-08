using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(5)]
    public class HU05_EliminarProductoTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Order(1), Category("HU-05 Eliminar")]
        [Description("Camino feliz: Confirma eliminación y el producto desaparece incluso tras recargar.")]
        public void HU05_CaminoFeliz_EliminarProductoConfirmado()
        {
            var productos = AutenticarYEntrar();
            var nombreBorrar = $"Cable HDMI Temporal {DateTime.Now:HHmmss}";

            productos.CrearProducto(nombreBorrar, "Accesorios", "450", "5");
            productos.AbrirEliminarPorNombre(nombreBorrar);

            Assert.That(productos.ObtenerTituloConfirmacionDelete(), Does.Contain("Confirmar Eliminación"));
            CapturarEvidencia("PantallaConfirmarEliminacion");

            productos.ConfirmarEliminacion();
            CapturarEvidencia("ProductoEliminado");

            Assert.That(productos.ObtenerAlertaExito(), Does.Contain("Producto eliminado correctamente."));
            Driver.Navigate().Refresh();
            Assert.That(productos.ExisteProductoEnTabla(nombreBorrar), Is.False);
        }

        [Test, Order(2), Category("HU-05 Eliminar")]
        [Description("Prueba negativa: Presionar Cancelar mantiene el producto intacto en la tabla.")]
        public void HU05_PruebaNegativa_CancelarEliminacion()
        {
            var productos = AutenticarYEntrar();
            productos.AbrirEliminarPorNombre("Monitor Samsung 24 pulgadas");
            productos.CancelarEliminacion();

            CapturarEvidencia("EliminacionCancelada");

            Assert.That(productos.ObtenerAlertaExito(), Is.Empty);
            Assert.That(productos.ExisteProductoEnTabla("Monitor Samsung 24 pulgadas"), Is.True);
        }

        [Test, Order(99), Category("HU-05 Eliminar")]
        [Description("Prueba de límites: Eliminar el último producto muestra el estado vacío sin errores.")]
        public void HU05_PruebaLimites_EliminarUltimoProductoMuestraEstadoVacio()
        {
            var productos = AutenticarYEntrar();

            try
            {
                productos.EliminarTodosLosProductos();
                CapturarEvidencia("CatalogoVacioTrasEliminarUltimo");

                Assert.That(productos.TablaVisible(), Is.False);
                Assert.That(productos.ObtenerAlertaVacio(), Does.Contain("No se encontraron productos para mostrar."));
            }
            finally
            {
                // Restaura los 3 productos base para que futuras ejecuciones funcionen sin limpiar la Base de datos
                productos.CrearProducto("Laptop Dell Inspiron", "Tecnología", "45000", "10");
                productos.CrearProducto("Mouse Inalámbrico Logitech", "Accesorios", "1500", "35");
                productos.CrearProducto("Monitor Samsung 24 pulgadas", "Tecnología", "12500", "8");
            }
        }
    }
}