using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(6)]
    public class HU06_LogoutTests : BaseTest
    {
        [Test, Category("HU-06 Logout")]
        [Description("Camino feliz: Cerrar sesión limpia el acceso, redirige a Login y muestra confirmación.")]
        public void HU06_CaminoFeliz_CerrarSesionMuestraConfirmacion()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");

            Assert.That(Driver.Url, Does.Contain("/Productos"));

            login.CerrarSesion();
            CapturarEvidencia("LogoutConfirmado");

            Assert.That(Driver.Url, Does.Contain("/Account/Login"));
            Assert.That(login.ObtenerAlertaSalida(), Does.Contain("Sesión cerrada correctamente."));
            Assert.That(login.BotonLogoutVisible(), Is.False);
        }

        [Test, Category("HU-06 Logout")]
        [Description("Prueba negativa: Tras cerrar sesión se bloquean el botón Atrás y rutas protegidas.")]
        public void HU06_PruebaNegativa_BloqueoRutasYAtrasTrasLogout()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");
            login.CerrarSesion();

            Driver.Navigate().Back();
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));

            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos");
            Assert.That(Driver.Url, Does.Contain("/Account/Login"));

            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos/Create");
            CapturarEvidencia("BloqueoTrasLogout");
            Assert.That(Driver.Url, Does.Contain("/Account/Login"));
        }

        [Test, Category("HU-06 Logout")]
        [Description("Prueba de límites: Acceder a /Account/Logout sin sesión redirige a Login sin fallos.")]
        public void HU06_PruebaLimites_LogoutSinSesionNoFalla()
        {
            var login = new LoginPage(Driver, BaseUrl);
            Driver.Navigate().GoToUrl($"{BaseUrl}/Account/Logout");

            CapturarEvidencia("LogoutSinSesion");

            Assert.That(Driver.Url, Does.Contain("/Account/Login"));
            Assert.That(Driver.PageSource, Does.Not.Contain("An unhandled exception"));
            Assert.That(login.BotonLogoutVisible(), Is.False);
        }
    }
}