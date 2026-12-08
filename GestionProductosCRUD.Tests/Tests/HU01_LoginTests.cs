using GestionProductosCRUD.Tests.Pages;
using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;
using OpenQA.Selenium;

namespace GestionProductosCRUD.Tests.Tests
{
    [TestFixture, Order(1)]
    public class HU01_LoginTests : BaseTest
    {
        [Test, Category("HU-01 Login")]
        [Description("Camino feliz: Inicio de sesión con credenciales válidas redirige al inventario.")]
        public void HU01_CaminoFeliz_LoginValido()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();
            login.IniciarSesion("admin", "Admin123");

            CapturarEvidencia("InventarioTrasLogin");

            Assert.That(Driver.Url, Does.Contain("/Productos"));
            Assert.That(Driver.PageSource, Does.Contain("Inventario de Productos"));
            Assert.That(Driver.FindElements(By.Id("btnLogout")).Count, Is.EqualTo(1));
        }

        [Test, Category("HU-01 Login")]
        [Description("Prueba negativa: Acceso directo sin sesión redirige a Login y credenciales incorrectas muestran error.")]
        public void HU01_PruebaNegativa_CredencialesInvalidasYProteccionRuta()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Productos");
            Assert.That(Driver.Url, Does.Contain("/Account/Login"), "Debe bloquear acceso directo sin sesión.");

            var login = new LoginPage(Driver, BaseUrl);
            login.IniciarSesion("admin", "ClaveIncorrecta999");

            CapturarEvidencia("ErrorCredencialesInvalidas");

            Assert.That(Driver.Url, Does.Contain("/Account/Login"));
            Assert.That(login.ObtenerErrorGeneral(), Does.Contain("Credenciales inválidas."));
        }

        [Test, Category("HU-01 Login")]
        [Description("Prueba de límites: Campos vacíos y longitudes fuera de rango (3-50 usuario, 4-50 contraseña).")]
        public void HU01_PruebaLimites_CamposVaciosYLongitudesExtremas()
        {
            var login = new LoginPage(Driver, BaseUrl);
            login.IrALogin();

            // Límite inferior: campos vacíos
            login.IniciarSesion("", "");
            CapturarEvidencia("LoginCamposVacios");
            Assert.That(login.ObtenerErrorUsuario(), Does.Contain("obligatorio"));
            Assert.That(login.ObtenerErrorContrasena(), Does.Contain("obligatoria"));

            // Límite fuera de rango: usuario de 2 caracteres y contraseña de 51 caracteres
            login.IniciarSesion("ab", new string('x', 51));
            CapturarEvidencia("LoginFueraDeLongitud");
            Assert.That(login.ObtenerErrorUsuario(), Does.Contain("entre 3 y 50"));
            Assert.That(login.ObtenerErrorContrasena(), Does.Contain("entre 4 y 50"));
        }
    }
}