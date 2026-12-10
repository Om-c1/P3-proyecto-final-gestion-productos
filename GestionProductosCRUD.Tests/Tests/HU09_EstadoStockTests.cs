using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(9)]
    public class HU09_EstadoStockTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Category("HU-09 Stock Critico")]
        [Description("Camino feliz: Muestra badges según stock y filtra solo los productos críticos.")]
        public void HU09_CaminoFeliz_BadgesYFiltroSoloCritico()
        {
            var productos = AutenticarYEntrar();
            const string cat = "StockQA";
            const string pAgotado = "Cable Agotado QA";
            const string pBajo = "Hub Bajo QA";
            const string pDisp = "Teclado Disponible QA";

            try
            {
                productos.EliminarSiExiste(pAgotado);
                productos.EliminarSiExiste(pBajo);
                productos.EliminarSiExiste(pDisp);

                productos.CrearProducto(pAgotado, cat, "350", "0");
                productos.CrearProducto(pBajo, cat, "900", "3");
                productos.CrearProducto(pDisp, cat, "2200", "15");

                Assert.That(productos.ObtenerBadgeStockPorNombre(pAgotado), Is.EqualTo("Agotado"));
                Assert.That(productos.ObtenerBadgeStockPorNombre(pBajo), Is.EqualTo("Stock bajo"));
                Assert.That(productos.ObtenerBadgeStockPorNombre(pDisp), Is.EqualTo("Disponible"));
                CapturarEvidencia("BadgesEstadoStock");

                productos.Filtrar(categoria: cat, soloCritico: true);
                CapturarEvidencia("FiltroSoloStockCritico");

                Assert.That(productos.ExisteProductoEnTabla(pAgotado), Is.True);
                Assert.That(productos.ExisteProductoEnTabla(pBajo), Is.True);
                Assert.That(productos.ExisteProductoEnTabla(pDisp), Is.False);
            }
            finally
            {
                productos.EliminarSiExiste(pAgotado);
                productos.EliminarSiExiste(pBajo);
                productos.EliminarSiExiste(pDisp);
            }
        }

        [Test, Category("HU-09 Stock Critico")]
        [Description("Prueba negativa: Filtro crítico sin productos en rango muestra alerta de estado vacío.")]
        public void HU09_PruebaNegativa_FiltroCriticoSinResultados()
        {
            var productos = AutenticarYEntrar();
            const string cat = "StockNormalQA";
            const string prod = "Silla Normal QA";

            try
            {
                productos.EliminarSiExiste(prod);
                productos.CrearProducto(prod, cat, "7500", "20");

                productos.Filtrar(categoria: cat, soloCritico: true);
                CapturarEvidencia("FiltroCriticoVacio");

                Assert.That(productos.TablaVisible(), Is.False);
                Assert.That(productos.ObtenerAlertaVacio(), Does.Contain("No se encontraron productos para mostrar."));
            }
            finally
            {
                productos.EliminarSiExiste(prod);
            }
        }

        [Test, Category("HU-09 Stock Critico")]
        [Description("Prueba de límites: Verifica fronteras exactas de stock 0, 1, 5 y 6 en badges y filtro crítico.")]
        public void HU09_PruebaLimites_FronterasCeroUnoCincoSeis()
        {
            var productos = AutenticarYEntrar();
            const string cat = "FronteraStockQA";
            const string p0 = "Frontera Stock 0 QA";
            const string p1 = "Frontera Stock 1 QA";
            const string p5 = "Frontera Stock 5 QA";
            const string p6 = "Frontera Stock 6 QA";

            try
            {
                productos.EliminarSiExiste(p0);
                productos.EliminarSiExiste(p1);
                productos.EliminarSiExiste(p5);
                productos.EliminarSiExiste(p6);

                productos.CrearProducto(p0, cat, "100", "0");
                productos.CrearProducto(p1, cat, "100", "1");
                productos.CrearProducto(p5, cat, "100", "5");
                productos.CrearProducto(p6, cat, "100", "6");

                Assert.That(productos.ObtenerBadgeStockPorNombre(p0), Is.EqualTo("Agotado"));
                Assert.That(productos.ObtenerBadgeStockPorNombre(p1), Is.EqualTo("Stock bajo"));
                Assert.That(productos.ObtenerBadgeStockPorNombre(p5), Is.EqualTo("Stock bajo"));
                Assert.That(productos.ObtenerBadgeStockPorNombre(p6), Is.EqualTo("Disponible"));
                CapturarEvidencia("FronterasBadgesStock");

                productos.Filtrar(categoria: cat, soloCritico: true);
                CapturarEvidencia("FronterasFiltroCritico");

                Assert.That(productos.ExisteProductoEnTabla(p0), Is.True);
                Assert.That(productos.ExisteProductoEnTabla(p1), Is.True);
                Assert.That(productos.ExisteProductoEnTabla(p5), Is.True);
                Assert.That(productos.ExisteProductoEnTabla(p6), Is.False);
            }
            finally
            {
                productos.EliminarSiExiste(p0);
                productos.EliminarSiExiste(p1);
                productos.EliminarSiExiste(p5);
                productos.EliminarSiExiste(p6);
            }
        }
    }
}