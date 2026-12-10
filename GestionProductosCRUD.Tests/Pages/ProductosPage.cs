using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace GestionProductosCRUD.Tests.Pages
{
    public class ProductosPage
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl;

        public ProductosPage(IWebDriver driver, string baseUrl)
        {
            _driver = driver;
            _baseUrl = baseUrl;
        }

        public void IrAListado()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Productos");
            EsperarCargaCompleta();
        }

        public void IrACrear()
        {
            var enlace = _driver.FindElement(By.CssSelector("a[href*='/Productos/Create']"));
            enlace.Click();
            EsperarRecarga(enlace);
        }

        public void LlenarFormulario(string nombre, string categoria, string precio, string stock)
        {
            Escribir(By.Id("Nombre"), nombre);
            Escribir(By.Id("Categoria"), categoria);
            Escribir(By.Id("Precio"), precio);
            Escribir(By.Id("Stock"), stock);
        }

        public void EnviarFormulario()
        {
            var btn = _driver.FindElement(By.CssSelector("form button[type='submit']:not(#btnLogout)"));
            btn.Click();
            EsperarRespuestaFormulario(btn);
        }

        public void CrearProducto(string nombre, string categoria, string precio, string stock)
        {
            if (!_driver.Url.EndsWith("/Productos", StringComparison.OrdinalIgnoreCase))
            {
                IrAListado();
            }

            IrACrear();
            LlenarFormulario(nombre, categoria, precio, stock);
            EnviarFormulario();
        }

        public void Buscar(string termino)
        {
            Escribir(By.Name("busqueda"), termino);
            var btn = _driver.FindElement(By.CssSelector("form button[type='submit']:not(#btnLogout)"));
            btn.Click();
            EsperarRecarga(btn);
        }

        public void LimpiarBusqueda()
        {
            var btn = _driver.FindElement(By.LinkText("Limpiar"));
            btn.Click();
            EsperarRecarga(btn);
        }

        public void AbrirEditarPorNombre(string nombre)
        {
            var xpath = $"//table//tbody//tr[td[1][normalize-space()='{nombre}']]//a[contains(@class,'btn-warning')]";
            var btn = _driver.FindElement(By.XPath(xpath));
            btn.Click();
            EsperarRecarga(btn);
        }

        public void AbrirEliminarPorNombre(string nombre)
        {
            var xpath = $"//table//tbody//tr[td[1][normalize-space()='{nombre}']]//a[contains(@class,'btn-danger')]";
            var btn = _driver.FindElement(By.XPath(xpath));
            btn.Click();
            EsperarRecarga(btn);
        }

        public void ConfirmarEliminacion()
        {
            var btn = _driver.FindElement(By.CssSelector("form button[type='submit'].btn-danger:not(#btnLogout)"));
            btn.Click();
            EsperarRecarga(btn);
        }

        public void CancelarEliminacion()
        {
            var btn = _driver.FindElement(By.LinkText("Cancelar"));
            btn.Click();
            EsperarRecarga(btn);
        }

        public bool ExisteProductoEnTabla(string nombre) =>
            _driver.FindElements(By.CssSelector("table tbody tr"))
                   .Any(fila => fila.Text.Contains(nombre, StringComparison.OrdinalIgnoreCase));

        public int ContarFilasTabla() => _driver.FindElements(By.CssSelector("table tbody tr")).Count;

        public bool TablaVisible() => _driver.FindElements(By.CssSelector("table")).Count > 0;

        public string ObtenerAlertaExito() => ObtenerTextoSiExiste(By.CssSelector(".alert-success"));
        public string ObtenerAlertaVacio() => ObtenerTextoSiExiste(By.CssSelector(".alert-warning"));
        public string ObtenerTituloConfirmacionDelete() => ObtenerTextoSiExiste(By.CssSelector(".card-header h4"));
        public string ObtenerValorCampo(string id) => _driver.FindElement(By.Id(id)).GetAttribute("value") ?? string.Empty;

        public string ObtenerTodosLosErroresValidacion()
        {
            var mensajes = new List<string>();
            foreach (var el in _driver.FindElements(By.CssSelector(".text-danger, .validation-summary-errors")))
            {
                try
                {
                    var texto = el.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(texto))
                    {
                        mensajes.Add(texto);
                    }
                }
                catch (StaleElementReferenceException) { }
            }

            return string.Join(" | ", mensajes);
        }

        public void EliminarSiExiste(string nombre)
        {
            IrAListado();
            if (ExisteProductoEnTabla(nombre))
            {
                AbrirEliminarPorNombre(nombre);
                ConfirmarEliminacion();
            }
        }

        public void EliminarTodosLosProductos()
        {
            IrAListado();
            while (true)
            {
                var botonesEliminar = _driver.FindElements(By.CssSelector("table tbody tr a.btn-danger"));
                if (botonesEliminar.Count == 0) break;
                var primero = botonesEliminar[0];
                primero.Click();
                EsperarRecarga(primero);
                ConfirmarEliminacion();
            }
        }
        
        public void AbrirDetallePorNombre(string nombre)
        {
            var xpath = $"//table//tbody//tr[td[1][normalize-space()='{nombre}']]//a[contains(@class,'btn-info')]";
            _driver.FindElement(By.XPath(xpath)).Click();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElements(By.Id("detalleNombre")).Count > 0);
        }

        public string ObtenerAlertaError() => ObtenerTextoSiExiste(By.Id("errorAlert"));

        public string ObtenerTextoElemento(string id) => ObtenerTextoSiExiste(By.Id(id));

        public string ObtenerHrefExportarCsv() =>
            _driver.FindElement(By.Id("btnExportarCsv")).GetAttribute("href") ?? string.Empty;

        public void Filtrar(string? busqueda = null, string? categoria = null, string? orden = null, bool soloCritico = false)
        {
            if (busqueda != null) Escribir(By.Id("busqueda"), busqueda);

            if (categoria != null)
            {
                var selectCat = new SelectElement(_driver.FindElement(By.Id("filtroCategoria")));
                selectCat.SelectByValue(categoria);
            }

            if (orden != null)
            {
                var selectOrden = new SelectElement(_driver.FindElement(By.Id("filtroOrden")));
                selectOrden.SelectByValue(orden);
            }

            var chk = _driver.FindElement(By.Id("chkSoloCritico"));
            if (chk.Selected != soloCritico) chk.Click();

            var btn = _driver.FindElement(By.Id("btnFiltrar"));
            btn.Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d =>
            {
                try
                {
                    _ = btn.Enabled;
                    return false;
                }
                catch (WebDriverException)
                {
                    return true;
                }
            });
            wait.Until(d => d.FindElements(By.Id("formFiltros")).Count > 0);
        }

        public List<string> ObtenerNombresEnOrden()
        {
            var nombres = new List<string>();
            var celdas = _driver.FindElements(By.CssSelector("table tbody tr td:first-child"));
            foreach (var celda in celdas)
            {
                nombres.Add(celda.Text.Trim());
            }
            return nombres;
        }

        public string ObtenerCategoriaSeleccionada()
        {
            var select = new SelectElement(_driver.FindElement(By.Id("filtroCategoria")));
            return select.SelectedOption.GetAttribute("value") ?? string.Empty;
        }

        public string ObtenerOrdenSeleccionado()
        {
            var select = new SelectElement(_driver.FindElement(By.Id("filtroOrden")));
            return select.SelectedOption.GetAttribute("value") ?? string.Empty;
        }

        public string ObtenerBadgeStockPorNombre(string nombre)
        {
            var xpath = $"//table//tbody//tr[td[1][normalize-space()='{nombre}']]//span[contains(@class,'estado-stock')]";
            return ObtenerTextoSiExiste(By.XPath(xpath));
        }

        private void EsperarCargaCompleta()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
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

            EsperarCargaCompleta();
        }

        private void EsperarRespuestaFormulario(IWebElement botonAnterior)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            try
            {
                wait.Until(d =>
                {
                    try
                    {
                        _ = botonAnterior.Enabled;
                    }
                    catch (WebDriverException)
                    {
                        return true;
                    }

                    return d.FindElements(By.CssSelector(".field-validation-error"))
                            .Any(e => !string.IsNullOrWhiteSpace(e.Text));
                });
            }
            catch (WebDriverTimeoutException) { }

            EsperarCargaCompleta();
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