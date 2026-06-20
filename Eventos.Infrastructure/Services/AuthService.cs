using ErrorOr;
using Eventos.Application.Features.Auth;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Errors;
using Eventos.Infrastructure.Auth;

namespace Eventos.Infrastructure.Services;

public class AuthService(
    IUsuarioRepository usuarioRepository, IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task<ErrorOr<LoginResponse>> LoginAsync(
        string username, string password, CancellationToken cancellationToken)
    {
        var usuario = await usuarioRepository.GetByUsernameAsync(username, cancellationToken);

        if (usuario is null || !Pbkdf2PasswordHasher.Verify(password, usuario.PasswordHash))
        {
            return DomainErrors.Auth.CredencialesInvalidas;
        }

        var (token, expiraEn) = jwtTokenGenerator.GenerarToken(usuario.Username);

        return new LoginResponse(usuario.Username, token, expiraEn);
    }
}
