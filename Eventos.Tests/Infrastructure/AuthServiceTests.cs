using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Entities;
using Eventos.Domain.Errors;
using Eventos.Infrastructure.Auth;
using Eventos.Infrastructure.Services;
using NSubstitute;
using Xunit;

namespace Eventos.Tests.Infrastructure;

public class AuthServiceTests
{
    private readonly IUsuarioRepository _usuarioRepository = Substitute.For<IUsuarioRepository>();
    private readonly IJwtTokenGenerator _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_usuarioRepository, _jwtTokenGenerator);
    }

    [Fact]
    public async Task LoginAsync_ConUsuarioInexistente_DevuelveCredencialesInvalidas()
    {
        _usuarioRepository.GetByUsernameAsync("admin", Arg.Any<CancellationToken>()).Returns((Usuario?)null);

        var resultado = await _service.LoginAsync("admin", "Admin123!", CancellationToken.None);

        Assert.Equal(DomainErrors.Auth.CredencialesInvalidas, resultado.FirstError);
    }

    [Fact]
    public async Task LoginAsync_ConContrasenaIncorrecta_DevuelveCredencialesInvalidas()
    {
        var usuario = new Usuario(Guid.NewGuid(), "admin", Pbkdf2PasswordHasher.HashPassword("Admin123!"));
        _usuarioRepository.GetByUsernameAsync("admin", Arg.Any<CancellationToken>()).Returns(usuario);

        var resultado = await _service.LoginAsync("admin", "ClaveIncorrecta", CancellationToken.None);

        Assert.Equal(DomainErrors.Auth.CredencialesInvalidas, resultado.FirstError);
    }

    [Fact]
    public async Task LoginAsync_ConCredencialesCorrectas_DevuelveTokenGenerado()
    {
        var usuario = new Usuario(Guid.NewGuid(), "admin", Pbkdf2PasswordHasher.HashPassword("Admin123!"));
        _usuarioRepository.GetByUsernameAsync("admin", Arg.Any<CancellationToken>()).Returns(usuario);
        var expiraEn = new DateTime(2026, 1, 1);
        _jwtTokenGenerator.GenerarToken("admin").Returns(("token-generado", expiraEn));

        var resultado = await _service.LoginAsync("admin", "Admin123!", CancellationToken.None);

        Assert.False(resultado.IsError);
        Assert.Equal("admin", resultado.Value.Username);
        Assert.Equal("token-generado", resultado.Value.Token);
        Assert.Equal(expiraEn, resultado.Value.ExpiraEn);
    }
}
