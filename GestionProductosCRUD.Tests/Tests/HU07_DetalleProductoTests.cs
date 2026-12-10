using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(7)]
    public class HU07_DetalleProductoTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Category("HU-07 Detalle")]
        [Description("Camino feliz: Muestra todos los campos del producto, calcula Precio x Stock y permite volver.")]
        public void HU07_CaminoFeliz_VerDetalleYValorInventario()
        {
            var productos = AutenticarYEntrar();
            const string nombreProd = "Monitor Curvo Detalle QA";

            try
            {
                productos.EliminarSiExiste(nombreProd);
                productos.CrearProducto(nombreProd, "Tecnología", "15000", "4");

                productos.AbrirDetallePorNombre(nombreProd);
                CapturarEvidencia("DetalleProductoValido");

                var valorEsperado = (15000.00m * 4).ToString("N2");

                Assert.That(Driver.Url, Does.Contain("/Productos/Details/"));
                Assert.That(productos.ObtenerTextoElemento("detalleNombre"), Is.EqualTo(nombreProd));
                Assert.That(productos.ObtenerTextoElemento("detalleCategoria"), Does.Contain("Tecnología"));
                Assert.That(productos.ObtenerTextoElemento("detalleStock"), Does.Contain("4"));
                Assert.That(productos.ObtenerTextoElemento("detalleValorInventario"), Does.Contain(valorEsperado));
                Assert.That(Driver.FindElements(By.Id("btnDetalleEditar")).Count, Is.EqualTo(1));
                Assert.That(Driver.FindElements(By.Id("btnDetalleVolver")).Count, Is.EqualTo(1));

                Driver.FindElement(By.Id("btnDetalleVolver")).Click();
                var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
                wait.Until(d => d.FindElements(By.Id("formFiltros")).Count > 0);
                Assert.That(Driver.Url, Does.Contain("/Productos"));
            }
            finally
            {
                productos.EliminarSiExiste(nombreProd);
            }
        }

        [Test, Category("HU-07 Detalle")]
        [Description("Prueba negativa: ID inexistente o faltante redirige al listado con alerta de error controlada.")]
        public void HU07_PruebaNegativa_IdInexistenteYIdNulo()
        {
            var productos = AutenticarYEntrar();

            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos/Details/99999");
            CapturarEvidencia("DetalleIdInexistente");

            Assert.That(Driver.PageSource, Does.Not.Contain("An unhandled exception"));
            Assert.That(productos.ObtenerAlertaError(), Does.Contain("El producto solicitado no existe."));

            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos/Details");
            Assert.That(Driver.PageSource, Does.Not.Contain("An unhandled exception"));
            Assert.That(productos.ObtenerAlertaError(), Does.Contain("Debe indicar un producto válido"));
        }

        [Test, Category("HU-07 Detalle")]
        [Description("Prueba de límites: Calcula RD$ 0.00 con stock cero y formatea sin desbordamiento en topes máximos.")]
        public void HU07_PruebaLimites_StockCeroYValoresMaximos()
        {
            var productos = AutenticarYEntrar();
            const string prodCero = "Prod Detalle Cero";
            const string prodMax = "Prod Detalle Maximo";

            try
            {
                productos.EliminarSiExiste(prodCero);
                productos.EliminarSiExiste(prodMax);

                productos.CrearProducto(prodCero, "Pruebas", "150.50", "0");
                productos.AbrirDetallePorNombre(prodCero);
                CapturarEvidencia("DetalleStockCero");
                Assert.That(productos.ObtenerTextoElemento("detalleValorInventario"), Does.Contain(0m.ToString("N2")));

                productos.CrearProducto(prodMax, "Pruebas", "999999.99", "100000");
                productos.AbrirDetallePorNombre(prodMax);
                CapturarEvidencia("DetalleValoresMaximos");

                var maximoEsperado = (999999.99m * 100000).ToString("N2");
                Assert.That(productos.ObtenerTextoElemento("detalleValorInventario"), Does.Contain(maximoEsperado));
                Assert.That(Driver.PageSource, Does.Not.Contain("An unhandled exception"));
            }
            finally
            {
                productos.EliminarSiExiste(prodCero);
                productos.EliminarSiExiste(prodMax);
            }
        }
    }
}