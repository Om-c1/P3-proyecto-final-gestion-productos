using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(2)]
    public class HU02_CrearProductoTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Category("HU-02 Crear")]
        [Description("Camino feliz: Registrar producto válido lo muestra en la tabla con alerta de éxito.")]
        public void HU02_CaminoFeliz_CrearProductoValido()
        {
            var productos = AutenticarYEntrar();
            var nombreUnico = $"Teclado Mecánico QA {DateTime.Now:HHmmss}";

            try
            {
                productos.CrearProducto(nombreUnico, "Accesorios", "2500", "15");
                CapturarEvidencia("ProductoCreado");

                Assert.That(productos.ObtenerAlertaExito(), Does.Contain("Producto creado correctamente."));
                Assert.That(productos.ExisteProductoEnTabla(nombreUnico), Is.True);
            }
            finally
            {
                productos.EliminarSiExiste(nombreUnico);
            }
        }

        [Test, Category("HU-02 Crear")]
        [Description("Prueba negativa: Bloquea campos vacíos, números negativos y nombre duplicado.")]
        public void HU02_PruebaNegativa_CamposVaciosNegativosYDuplicado()
        {
            var productos = AutenticarYEntrar();
            productos.IrACrear();

            // 1. Campos vacíos
            productos.LlenarFormulario("", "", "", "");
            productos.EnviarFormulario();
            var erroresVacios = productos.ObtenerTodosLosErroresValidacion();
            Assert.That(erroresVacios, Does.Contain("El nombre es obligatorio."));
            Assert.That(erroresVacios, Does.Contain("La categoría es obligatoria."));

            // 2. Precio y stock negativos
            productos.LlenarFormulario("Producto Negativo", "Pruebas", "-10", "-5");
            productos.EnviarFormulario();
            var erroresNegativos = productos.ObtenerTodosLosErroresValidacion();
            CapturarEvidencia("ErroresNegativos");
            Assert.That(erroresNegativos, Does.Contain("El precio debe ser mayor que 0."));
            Assert.That(erroresNegativos, Does.Contain("El stock no puede ser negativo."));

            // 3. Nombre duplicado (Laptop Dell Inspiron viene precargada)
            productos.LlenarFormulario("Laptop Dell Inspiron", "Tecnología", "15000", "3");
            productos.EnviarFormulario();
            CapturarEvidencia("ErrorNombreDuplicado");
            Assert.That(productos.ObtenerTodosLosErroresValidacion(), Does.Contain("Ya existe un producto con ese nombre."));
        }

        [Test, Category("HU-02 Crear")]
        [Description("Prueba de límites: Rechaza 101/51 chars, precio 0 y stock 100001; acepta 100/50 chars, precio 0.01 y stock 0.")]
        public void HU02_PruebaLimites_FronterasValidasEInvalidas()
        {
            var productos = AutenticarYEntrar();
            productos.IrACrear();

            // Bordes inválidos
            productos.LlenarFormulario(new string('A', 101), new string('B', 51), "0", "100001");
            productos.EnviarFormulario();
            CapturarEvidencia("LimitesInvalidosCrear");
            var errores = productos.ObtenerTodosLosErroresValidacion();
            Assert.That(errores, Does.Contain("Máximo 100 caracteres."));
            Assert.That(errores, Does.Contain("Máximo 50 caracteres."));
            Assert.That(Driver.Url, Does.Contain("/Productos/Create"));

            // Bordes válidos exactos
            var nombre100 = "L" + new string('x', 95) + DateTime.Now.ToString("mmss");
            var categoria50 = new string('C', 50);

            try
            {
                productos.LlenarFormulario(nombre100, categoria50, "0.01", "0");
                productos.EnviarFormulario();
                CapturarEvidencia("LimitesValidosCrear");

                Assert.That(productos.ObtenerAlertaExito(), Does.Contain("Producto creado correctamente."));
                Assert.That(productos.ExisteProductoEnTabla(nombre100), Is.True);
            }
            finally
            {
                productos.EliminarSiExiste(nombre100);
            }
        }
    }
}