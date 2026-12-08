using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(3)]
    public class HU03_ConsultarProductosTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Category("HU-03 Consultar")]
        [Description("Camino feliz: Carga tabla inicial, filtra por término válido y restaura con Limpiar.")]
        public void HU03_CaminoFeliz_ListarBuscarYLimpiar()
        {
            var productos = AutenticarYEntrar();
            Assert.That(productos.ExisteProductoEnTabla("Laptop Dell Inspiron"), Is.True);

            productos.Buscar("Mouse");
            CapturarEvidencia("BusquedaExitosaMouse");

            Assert.That(productos.ExisteProductoEnTabla("Mouse Inalámbrico Logitech"), Is.True);
            Assert.That(productos.ExisteProductoEnTabla("Laptop Dell Inspiron"), Is.False);

            productos.LimpiarBusqueda();
            Assert.That(productos.ContarFilasTabla(), Is.GreaterThanOrEqualTo(3));
        }

        [Test, Category("HU-03 Consultar")]
        [Description("Prueba negativa: Búsqueda inexistente oculta la tabla y muestra alerta de estado vacío.")]
        public void HU03_PruebaNegativa_BusquedaSinCoincidencias()
        {
            var productos = AutenticarYEntrar();
            productos.Buscar("ProductoInexistenteXYZ999");

            CapturarEvidencia("BusquedaSinResultados");

            Assert.That(productos.TablaVisible(), Is.False);
            Assert.That(productos.ObtenerAlertaVacio(), Does.Contain("No se encontraron productos para mostrar."));
        }

        [Test, Category("HU-03 Consultar")]
        [Description("Prueba de límites: Búsqueda de 1 carácter, solo espacios y 100 caracteres especiales.")]
        public void HU03_PruebaLimites_UnCaracterEspaciosYEspeciales()
        {
            var productos = AutenticarYEntrar();

            // 1 carácter
            productos.Buscar("a");
            Assert.That(Driver.PageSource, Does.Not.Contain("An unhandled exception"));

            // Solo espacios: debe mostrar el catálogo completo
            productos.Buscar("     ");
            Assert.That(productos.ContarFilasTabla(), Is.GreaterThanOrEqualTo(1));

            // 100 caracteres con símbolos especiales
            var cadenaEspecial = string.Concat(Enumerable.Repeat("@#$%&*!?", 12)) + "1234";
            productos.Buscar(cadenaEspecial);
            CapturarEvidencia("BusquedaCaracteresEspeciales");

            Assert.That(productos.ObtenerAlertaVacio(), Does.Contain("No se encontraron productos para mostrar."));
        }
    }
}