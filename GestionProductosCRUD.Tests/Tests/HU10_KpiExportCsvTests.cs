using System.Net;
using System.Text;
using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(10)]
    public class HU10_KpiExportCsvTests : BaseTest
    {
        private ProductosPage AutenticarYEntrar()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            return new ProductosPage(Driver, BaseUrl);
        }

        private (HttpStatusCode Status, string ContentType, byte[] Bytes) DescargarCsv(string url, bool usarSesion)
        {
            var destino = url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? url : $"{BaseUrl}{url}";
            using var handler = new HttpClientHandler { AllowAutoRedirect = false };
            using var client = new HttpClient(handler);
            using var req = new HttpRequestMessage(HttpMethod.Get, destino);

            if (usarSesion)
            {
                var cookies = new List<string>();
                foreach (var c in Driver.Manage().Cookies.AllCookies)
                {
                    cookies.Add($"{c.Name}={c.Value}");
                }
                if (cookies.Count > 0)
                {
                    req.Headers.Add("Cookie", string.Join("; ", cookies));
                }
            }

            var resp = client.Send(req);
            var contentType = resp.Content.Headers.ContentType?.ToString() ?? string.Empty;
            var bytes = resp.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            return (resp.StatusCode, contentType, bytes);
        }

        [Test, Category("HU-10 KPIs y CSV")]
        [Description("Camino feliz: Valida las 4 tarjetas KPI filtradas y descarga CSV, UTF-8 con encabezados y montos exactos.")]
        public void HU10_CaminoFeliz_KpisYExportarCsvValido()
        {
            var productos = AutenticarYEntrar();
            const string cat = "KpiExportQA";
            const string p1 = "Teclado Óptico QA";
            const string p2 = "Monitor LED QA";

            try
            {
                productos.EliminarSiExiste(p1);
                productos.EliminarSiExiste(p2);

                productos.CrearProducto(p1, cat, "1000", "4");
                productos.CrearProducto(p2, cat, "2500.50", "10");

                productos.Filtrar(categoria: cat);
                CapturarEvidencia("KpisFiltrados");

                var valorEsperado = (29005.00m).ToString("N2");
                Assert.That(productos.ObtenerTextoElemento("kpiTotalProductos"), Is.EqualTo("2"));
                Assert.That(productos.ObtenerTextoElemento("kpiTotalUnidades"), Is.EqualTo("14"));
                Assert.That(productos.ObtenerTextoElemento("kpiValorTotal"), Does.Contain(valorEsperado));
                Assert.That(productos.ObtenerTextoElemento("kpiStockCritico"), Is.EqualTo("1"));

                var urlCsv = productos.ObtenerHrefExportarCsv();
                Assert.That(urlCsv, Does.Contain("/Productos/ExportarCsv"));
                Assert.That(urlCsv, Does.Contain(cat));

                var (status, contentType, bytes) = DescargarCsv(urlCsv, usarSesion: true);
                Assert.That(status, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(contentType, Does.Contain("text/csv"));
                Assert.That(bytes.Length, Is.GreaterThan(3));
                Assert.That(bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF, Is.True);

                var textoCsv = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                Assert.That(textoCsv, Does.StartWith("Id,Nombre,Categoria,Precio,Stock,ValorInventario,FechaRegistro"));
                Assert.That(textoCsv, Does.Contain($"\"{p1}\",\"{cat}\",1000.00,4,4000.00,"));
                Assert.That(textoCsv, Does.Contain($"\"{p2}\",\"{cat}\",2500.50,10,25005.00,"));
            }
            finally
            {
                productos.EliminarSiExiste(p1);
                productos.EliminarSiExiste(p2);
            }
        }

        [Test, Category("HU-10 KPIs y CSV")]
        [Description("Prueba negativa: Acceder a ExportarCsv sin sesión redirige a Login y no entrega el archivo.")]
        public void HU10_PruebaNegativa_ExportarCsvSinSesionRedirigeALogin()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos/ExportarCsv");
            CapturarEvidencia("ExportarCsvSinSesion");

            Assert.That(Driver.Url, Does.Contain("/Account/Login"));

            var (status, contentType, _) = DescargarCsv("/Productos/ExportarCsv", usarSesion: false);
            Assert.That(status, Is.EqualTo(HttpStatusCode.Redirect));
            Assert.That(contentType, Does.Not.Contain("text/csv"));
        }

        [Test, Category("HU-10 KPIs y CSV")]
        [Description("Prueba de límites: Catálogo vacío muestra KPIs en cero y CSV escap comas sin romper columnas.")]
        public void HU10_PruebaLimites_CatalogoVacioYComasEnCsv()
        {
            var productos = AutenticarYEntrar();
            const string cat = "ComaQA";
            const string prodComa = "Combo Teclado, Mouse QA";

            try
            {
                productos.Filtrar(busqueda: "SinResultadosKpiPrueba");
                CapturarEvidencia("KpisCatalogoVacio");

                Assert.That(productos.ObtenerTextoElemento("kpiTotalProductos"), Is.EqualTo("0"));
                Assert.That(productos.ObtenerTextoElemento("kpiTotalUnidades"), Is.EqualTo("0"));
                Assert.That(productos.ObtenerTextoElemento("kpiValorTotal"), Does.Contain(0m.ToString("N2")));
                Assert.That(productos.ObtenerTextoElemento("kpiStockCritico"), Is.EqualTo("0"));

                var urlVacio = productos.ObtenerHrefExportarCsv();
                var (statusVacio, _, bytesVacio) = DescargarCsv(urlVacio, usarSesion: true);
                Assert.That(statusVacio, Is.EqualTo(HttpStatusCode.OK));
                var lineasVacio = Encoding.UTF8.GetString(bytesVacio, 3, bytesVacio.Length - 3)
                    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                Assert.That(lineasVacio.Length, Is.EqualTo(1));

                productos.EliminarSiExiste(prodComa);
                productos.CrearProducto(prodComa, cat, "1250.75", "0");

                productos.Filtrar(categoria: cat);
                CapturarEvidencia("KpiProductoConComa");

                Assert.That(productos.ObtenerTextoElemento("kpiTotalProductos"), Is.EqualTo("1"));
                Assert.That(productos.ObtenerTextoElemento("kpiStockCritico"), Is.EqualTo("1"));

                var urlComa = productos.ObtenerHrefExportarCsv();
                var (statusComa, _, bytesComa) = DescargarCsv(urlComa, usarSesion: true);
                Assert.That(statusComa, Is.EqualTo(HttpStatusCode.OK));

                var textoComa = Encoding.UTF8.GetString(bytesComa, 3, bytesComa.Length - 3);
                Assert.That(textoComa, Does.Contain($"\"{prodComa}\",\"{cat}\",1250.75,0,0.00,"));
            }
            finally
            {
                productos.EliminarSiExiste(prodComa);
            }
        }
    }
}