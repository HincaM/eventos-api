using ErrorOr;
using Eventos.Application.Features.Auth;

namespace Eventos.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ErrorOr<LoginResponse>> LoginAsync(string username, string password, CancellationToken cancellationToken);
}
