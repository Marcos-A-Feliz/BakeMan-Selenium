using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [Test, Description("LOG-01 | HU-03 | Camino feliz")]
    public void TC_LOG_01_CaminoFeliz_LoginValido()
    {
        var list = LoginAsAdmin().WaitLoaded();
        Assert.That(list.CurrentPath, Is.EqualTo("/Ingredients"));
        Assert.That(list.Exists("lnkLogout"), Is.True, "Debe verse el enlace Cerrar sesion");
    }

    [Test, Description("LOG-02 | HU-03 | Negativa")]
    public void TC_LOG_02_Negativa_PasswordIncorrecta()
    {
        var login = new LoginPage(Driver).Open();
        login.LoginAs(TestConfig.User, "ClaveMala1");
        Assert.That(login.ErrorText, Is.EqualTo("Usuario o contraseña incorrectos"));
        Assert.That(login.CurrentPath, Is.EqualTo("/Account/Login"));
        Assert.That(login.HasLogoutLink, Is.False);
    }

    [Test, Description("LOG-03 | HU-03 | Limites")]
    public void TC_LOG_03_Limites_CamposVaciosYUsuarioLargo()
    {
        var login = new LoginPage(Driver).Open();
        login.LoginAs("", "");
        Assert.That(login.ErrorText, Is.EqualTo("Usuario o contraseña incorrectos"), "Campos vacios");

        login.Open().LoginAs(new string('a', 256), TestConfig.Password);
        Assert.That(login.ErrorText, Is.EqualTo("Usuario o contraseña incorrectos"), "Usuario de 256 caracteres");
        Assert.That(login.CurrentPath, Is.EqualTo("/Account/Login"));
    }
}
