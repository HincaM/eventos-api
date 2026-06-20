using Eventos.Application.Features.Auth.Commands.Login;
using Xunit;

namespace Eventos.Tests.Application;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public async Task Validar_ConCredencialesPresentes_NoDevuelveErrores()
    {
        var resultado = await _validator.ValidateAsync(new LoginCommand("admin", "Admin123!"));

        Assert.True(resultado.IsValid);
    }

    [Theory]
    [InlineData("", "Admin123!")]
    [InlineData("admin", "")]
    public async Task Validar_ConCamposVacios_DevuelveError(string username, string password)
    {
        var resultado = await _validator.ValidateAsync(new LoginCommand(username, password));

        Assert.False(resultado.IsValid);
    }
}
