using ErrorOr;
using MediatR;

namespace Eventos.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string Username, string Password) : IRequest<ErrorOr<LoginResponse>>;
