using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class SearchIngredientTests : BaseTest
{
    [Test, Description("REA-01 | HU-05 | Camino feliz")]
    public void TC_REA_01_CaminoFeliz_BusquedaParcial()
    {
        var list = LoginAsAdmin().WaitLoaded();
        list.Search("harina");
        Assert.That(list.RowCount, Is.GreaterThan(0));
        Assert.That(list.RowNames.All(n => n.Contains("harina", StringComparison.OrdinalIgnoreCase)), Is.True,
            "Todas las filas deben contener 'harina'");
    }

    [Test, Description("REA-02 | HU-05 | Negativa")]
    public void TC_REA_02_Negativa_SinResultados()
    {
        var list = LoginAsAdmin().WaitLoaded();
        list.Search("zzzNoExiste");
        Assert.That(list.RowCount, Is.EqualTo(0));
        Assert.That(list.NoResultsText, Is.EqualTo("No se encontraron ingredientes"));
    }

    [Test, Description("REA-03 | HU-05 | Limites")]
    public void TC_REA_03_Limites_TextoCortoLargoYEspeciales()
    {
        var list = LoginAsAdmin().WaitLoaded();
        list.Search("a");
        Assert.That(list.Exists("tblIngredients"), Is.True, "1 caracter");

        list.Search(new string('x', 150));
        Assert.That(list.NoResultsText, Is.EqualTo("No se encontraron ingredientes"), "150 caracteres");

        list.Search("'<>&\"");
        Assert.That(list.Exists("tblIngredients"), Is.True, "Caracteres especiales sin error 500");
    }
}
