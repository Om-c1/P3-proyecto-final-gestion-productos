using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(4)]
    public class HU04_ActualizarProductoTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Category("HU-04 Actualizar")]
        [Description("Camino feliz: Precarga datos actuales, actualiza valores válidos y persiste en la tabla.")]
        public void HU04_CaminoFeliz_EditarProductoExistente()
        {
            var productos = AutenticarYEntrar();
            var nombreOriginal = $"Audífonos Base {DateTime.Now:HHmmss}";
            var nombreEditado = $"Audífonos Pro {DateTime.Now:HHmmss}";

            try
            {
                productos.CrearProducto(nombreOriginal, "Audio", "1200", "10");
                productos.AbrirEditarPorNombre(nombreOriginal);

                Assert.That(productos.ObtenerValorCampo("Nombre"), Is.EqualTo(nombreOriginal));

                productos.LlenarFormulario(nombreEditado, "Audio Pro", "1850", "25");
                productos.EnviarFormulario();
                CapturarEvidencia("ProductoActualizado");

                Assert.That(productos.ObtenerAlertaExito(), Does.Contain("Producto actualizado correctamente."));
                Assert.That(productos.ExisteProductoEnTabla(nombreEditado), Is.True);
            }
            finally
            {
                productos.EliminarSiExiste(nombreEditado);
                productos.EliminarSiExiste(nombreOriginal);
            }
        }

        [Test, Category("HU-04 Actualizar")]
        [Description("Prueba negativa: Bloquea edición con campos vacíos, negativos o nombre de otro producto.")]
        public void HU04_PruebaNegativa_EditarConDatosInvalidosYDuplicado()
        {
            var productos = AutenticarYEntrar();
            productos.AbrirEditarPorNombre("Mouse Inalámbrico Logitech");

            // Vacío y negativos
            productos.LlenarFormulario("", "Accesorios", "-50", "-2");
            productos.EnviarFormulario();
            var errores = productos.ObtenerTodosLosErroresValidacion();
            Assert.That(errores, Does.Contain("El nombre es obligatorio."));
            Assert.That(errores, Does.Contain("El precio debe ser mayor que 0."));

            // Nombre duplicado de otro producto existente
            productos.LlenarFormulario("Laptop Dell Inspiron", "Accesorios", "1200", "20");
            productos.EnviarFormulario();
            CapturarEvidencia("ErrorEditarDuplicado");
            Assert.That(productos.ObtenerTodosLosErroresValidacion(), Does.Contain("Ya existe otro producto con ese nombre."));
        }

        [Test, Category("HU-04 Actualizar")]
        [Description("Prueba de límites: Bloquea 101 chars y stock 100001; guarda bordes máximos válidos (100 chars, 999999.99, 100000).")]
        public void HU04_PruebaLimites_EditarValoresFrontera()
        {
            var productos = AutenticarYEntrar();
            var nombreTemp = $"Webcam Limite {DateTime.Now:HHmmss}";
            var nombre100 = "E" + new string('z', 95) + DateTime.Now.ToString("mmss");

            try
            {
                productos.CrearProducto(nombreTemp, "Video", "3000", "8");
                productos.AbrirEditarPorNombre(nombreTemp);

                // Fuera de límite superior
                productos.LlenarFormulario(new string('M', 101), new string('N', 51), "0", "100001");
                productos.EnviarFormulario();
                CapturarEvidencia("LimitesInvalidosEditar");
                Assert.That(Driver.Url, Does.Contain("/Productos/Edit"));

                // Límites máximos válidos
                productos.LlenarFormulario(nombre100, new string('V', 50), "999999.99", "100000");
                productos.EnviarFormulario();
                CapturarEvidencia("LimitesValidosEditar");

                Assert.That(productos.ObtenerAlertaExito(), Does.Contain("Producto actualizado correctamente."));
                Assert.That(productos.ExisteProductoEnTabla(nombre100), Is.True);
            }
            finally
            {
                productos.EliminarSiExiste(nombre100);
                productos.EliminarSiExiste(nombreTemp);
            }
        }
    }
}