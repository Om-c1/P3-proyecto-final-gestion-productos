using GestionProductosCRUD.Tests.Utils;
using NUnit.Framework;

[SetUpFixture]
public class TestSuiteSetup
{
    [OneTimeSetUp]
    public void GlobalSetup()
    {
        ReportManager.LimpiarEvidenciasPrevias();
        ReportManager.GetExtent();
    }

    [OneTimeTearDown]
    public void GlobalTearDown()
    {
        ReportManager.Flush();
    }
}