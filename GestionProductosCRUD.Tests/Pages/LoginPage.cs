using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace GestionProductosCRUD.Tests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl;

        private By InputUsuario => By.Id("Usuario");
        private By InputContrasena => By.Id("Contrasena");
        private By BtnLogin => By.Id("btnLogin");
        private By ErrorResumen => By.Id("loginError");
        private By ErrorUsuario => By.CssSelector("span[data-valmsg-for='Usuario']");
        private By ErrorContrasena => By.CssSelector("span[data-valmsg-for='Contrasena']");

        public LoginPage(IWebDriver driver, string baseUrl)
        {
            _driver = driver;
            _baseUrl = baseUrl;
        }

        public void IrALogin() => _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");

        public void IniciarSesion(string usuario, string contrasena)
        {
            Escribir(InputUsuario, usuario);
            Escribir(InputContrasena, contrasena);
            var btn = _driver.FindElement(BtnLogin);
            btn.Click();
            EsperarRecarga(btn);
        }

        public string ObtenerErrorGeneral() => ObtenerTextoSiExiste(ErrorResumen);
        public string ObtenerErrorUsuario() => ObtenerTextoSiExiste(ErrorUsuario);
        public string ObtenerErrorContrasena() => ObtenerTextoSiExiste(ErrorContrasena);
        public string ObtenerAlertaSalida() => ObtenerTextoSiExiste(By.Id("logoutAlert"));

        public bool BotonLogoutVisible() => _driver.FindElements(By.Id("btnLogout")).Count > 0;

        public void CerrarSesion()
        {
            _driver.FindElement(By.Id("btnLogout")).Click();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));
        }

       private void EsperarRecarga(IWebElement elementoAnterior)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                wait.Until(d =>
                {
                    try
                    {
                        _ = elementoAnterior.Enabled;
                        return false;
                    }
                    catch (WebDriverException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException) { }

            wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
        }

        private void Escribir(By locator, string texto)
        {
            var el = _driver.FindElement(locator);
            el.Click();
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(Keys.Delete);
            if (!string.IsNullOrEmpty(texto)) el.SendKeys(texto);
        }

        private string ObtenerTextoSiExiste(By locator)
        {
            var elementos = _driver.FindElements(locator);
            return elementos.Count > 0 ? elementos[0].Text.Trim() : string.Empty;
        }
    }
}