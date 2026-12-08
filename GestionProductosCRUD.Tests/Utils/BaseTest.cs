using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace GestionProductosCRUD.Tests.Utils
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver = null!;
        protected WebDriverWait Wait = null!;
        protected ExtentTest Test = null!;

        protected string BaseUrl =>
            Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5250";

        private static IWebDriver CrearDriver()
        {
            var browser = (Environment.GetEnvironmentVariable("BROWSER") ?? "chrome").Trim().ToLowerInvariant();

            if (browser == "edge")
            {
                var edgeOptions = new EdgeOptions();
                edgeOptions.AddArgument("--start-maximized");
                return new EdgeDriver(edgeOptions);
            }

            if (browser == "firefox")
            {
                var firefoxOptions = new FirefoxOptions();
                var driver = new FirefoxDriver(firefoxOptions);
                driver.Manage().Window.Maximize();
                return driver;
            }

            try
            {
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArgument("--start-maximized");
                chromeOptions.AddArgument("--disable-notifications");
                return new ChromeDriver(chromeOptions);
            }
            catch
            {
                var fallbackEdge = new EdgeOptions();
                fallbackEdge.AddArgument("--start-maximized");
                return new EdgeDriver(fallbackEdge);
            }
        }

        [SetUp]
        public void SetUp()
        {
            Driver = CrearDriver();
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            var testName = TestContext.CurrentContext.Test.Name;
            var description = TestContext.CurrentContext.Test.Properties.Get("Description")?.ToString() ?? string.Empty;
            var category = TestContext.CurrentContext.Test.Properties.Get("Category")?.ToString() ?? "General";

            Test = ReportManager.GetExtent().CreateTest(testName, description).AssignCategory(category);
        }

        protected void CapturarEvidencia(string etiqueta)
        {
            var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
            var nombreLimpio = string.Concat(
                $"{TestContext.CurrentContext.Test.Name}_{etiqueta}"
                .Split(Path.GetInvalidFileNameChars()));

            var filePath = Path.Combine(ReportManager.ScreenshotsFolder, $"{nombreLimpio}.png");
            screenshot.SaveAsFile(filePath);

            Test.Info(
                $"Captura: {etiqueta}",
                MediaEntityBuilder.CreateScreenCaptureFromBase64String(screenshot.AsBase64EncodedString, etiqueta).Build()
            );
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                var status = TestContext.CurrentContext.Result.Outcome.Status;
                var message = TestContext.CurrentContext.Result.Message;

                var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
                var finalName = string.Concat(
                    $"{TestContext.CurrentContext.Test.Name}_Final"
                    .Split(Path.GetInvalidFileNameChars()));

                var filePath = Path.Combine(ReportManager.ScreenshotsFolder, $"{finalName}.png");
                screenshot.SaveAsFile(filePath);

                var media = MediaEntityBuilder
                    .CreateScreenCaptureFromBase64String(screenshot.AsBase64EncodedString, "Estado final")
                    .Build();

                if (status == TestStatus.Passed)
                {
                    Test.Pass("Prueba aprobada correctamente.", media);
                }
                else if (status == TestStatus.Failed)
                {
                    Test.Fail($"Prueba fallida: {message}", media);
                }
                else
                {
                    Test.Warning($"Resultado: {status}", media);
                }
            }
           finally
            {
                ReportManager.Flush();
                Driver?.Quit();
                Driver?.Dispose();
            }
        }
    }
}