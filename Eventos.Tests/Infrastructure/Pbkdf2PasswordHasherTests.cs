using Eventos.Infrastructure.Auth;
using Xunit;

namespace Eventos.Tests.Infrastructure;

public class Pbkdf2PasswordHasherTests
{
    [Fact]
    public void Verify_ConLaContrasenaCorrecta_DevuelveTrue()
    {
        var hash = Pbkdf2PasswordHasher.HashPassword("Admin123!");

        Assert.True(Pbkdf2PasswordHasher.Verify("Admin123!", hash));
    }

    [Fact]
    public void Verify_ConLaContrasenaIncorrecta_DevuelveFalse()
    {
        var hash = Pbkdf2PasswordHasher.HashPassword("Admin123!");

        Assert.False(Pbkdf2PasswordHasher.Verify("OtraClave", hash));
    }

    [Fact]
    public void HashPassword_GeneraHashesDistintosParaLaMismaContrasena()
    {
        var hash1 = Pbkdf2PasswordHasher.HashPassword("Admin123!");
        var hash2 = Pbkdf2PasswordHasher.HashPassword("Admin123!");

        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void Verify_ConHashMalformado_DevuelveFalse()
    {
        Assert.False(Pbkdf2PasswordHasher.Verify("Admin123!", "hash-sin-formato-valido"));
    }
}
