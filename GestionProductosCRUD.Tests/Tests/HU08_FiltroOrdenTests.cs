using System.Diagnostics;
using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(8)]
    public class HU08_FiltroOrdenTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        [Test, Category("HU-08 Filtro y Orden")]
        [Description("Camino feliz: Filtra por categoría y ordena numéricamente por precio y stock manteniendo filtros.")]
        public void HU08_CaminoFeliz_FiltrarPorCategoriaYOrdenar()
        {
            var productos = AutenticarYEntrar();
            const string cat = "AudioQA";
            const string p1 = "Audifono Basico QA";
            const string p2 = "Bocina Media QA";
            const string p3 = "Consola Pro QA";

            try
            {
                productos.EliminarSiExiste(p1);
                productos.EliminarSiExiste(p2);
                productos.EliminarSiExiste(p3);

                productos.CrearProducto(p3, cat, "10000", "3");
                productos.CrearProducto(p1, cat, "950", "20");
                productos.CrearProducto(p2, cat, "2500", "10");

                productos.Filtrar(categoria: cat, orden: "precio_asc");
                CapturarEvidencia("FiltroCategoriaPrecioAsc");

                var ordenPrecio = productos.ObtenerNombresEnOrden();
                Assert.That(ordenPrecio, Is.EqualTo(new[] { p1, p2, p3 }));
                Assert.That(productos.ObtenerCategoriaSeleccionada(), Is.EqualTo(cat));
                Assert.That(productos.ObtenerOrdenSeleccionado(), Is.EqualTo("precio_asc"));

                productos.Filtrar(categoria: cat, orden: "stock_desc");
                CapturarEvidencia("FiltroCategoriaStockDesc");

                var ordenStock = productos.ObtenerNombresEnOrden();
                Assert.That(ordenStock, Is.EqualTo(new[] { p1, p2, p3 }));
                Assert.That(productos.ObtenerCategoriaSeleccionada(), Is.EqualTo(cat));
                Assert.That(productos.ObtenerOrdenSeleccionado(), Is.EqualTo("stock_desc"));
            }
            finally
            {
                productos.EliminarSiExiste(p1);
                productos.EliminarSiExiste(p2);
                productos.EliminarSiExiste(p3);
            }
        }

        [Test, Category("HU-08 Filtro y Orden")]
        [Description("Prueba negativa: Combinar categoría y texto sin coincidencias muestra alerta de vacío.")]
        public void HU08_PruebaNegativa_CategoriaYBusquedaSinCoincidencias()
        {
            var productos = AutenticarYEntrar();
            const string cat = "AudioQA";
            const string prod = "Microfono Prueba QA";

            try
            {
                productos.EliminarSiExiste(prod);
                productos.CrearProducto(prod, cat, "3200", "7");

                productos.Filtrar(busqueda: "sinCoincidenciaejemplo", categoria: cat);
                CapturarEvidencia("FiltroCombinadoVacio");

                Assert.That(productos.TablaVisible(), Is.False);
                Assert.That(productos.ObtenerAlertaVacio(), Does.Contain("No se encontraron productos para mostrar."));
            }
            finally
            {
                productos.EliminarSiExiste(prod);
            }
        }

        [Test, Category("HU-08 Filtro y Orden")]
        [Description("Prueba de límites: Parámetro orden inválido y opción Todas las categorías responden estables y rápido.")]
        public void HU08_PruebaLimites_OrdenInvalidoYTodasLasCategorias()
        {
            var productos = AutenticarYEntrar();

            var reloj = Stopwatch.StartNew();
            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos?orden=invalido");
            reloj.Stop();

            CapturarEvidencia("FiltroOrdenInvalido");

            Assert.That(Driver.PageSource, Does.Not.Contain("An unhandled exception"));
            Assert.That(productos.TablaVisible(), Is.True);
            Assert.That(productos.ObtenerOrdenSeleccionado(), Is.EqualTo(string.Empty));
            Assert.That(reloj.Elapsed.TotalSeconds, Is.LessThan(2.0));

            productos.Filtrar(categoria: "", orden: "");
            Assert.That(productos.ContarFilasTabla(), Is.GreaterThanOrEqualTo(1));
        }
    }
}