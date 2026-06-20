using ErrorOr;
using Eventos.Application.Interfaces.Services;
using MediatR;

namespace Eventos.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(IAuthService authService) : IRequestHandler<LoginCommand, ErrorOr<LoginResponse>>
{
    public Task<ErrorOr<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken) =>
        authService.LoginAsync(request.Username, request.Password, cancellationToken);
}
