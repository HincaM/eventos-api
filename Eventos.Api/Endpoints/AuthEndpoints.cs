using Eventos.Api.Common.Interfaces;
using Eventos.Application.Features.Auth.Commands.Login;
using MediatR;

namespace Eventos.Api.Endpoints;

public class AuthEndpoints : IEndpointsModule
{
    public void Register(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("auth").WithTags("Auth");

        group.MapPost("login", Login);
    }

    private static async Task<IResult> Login(LoginCommand command, ISender sender, CancellationToken cancellationToken)
        => (await sender.Send(command, cancellationToken)).Match(Results.Ok, Problem);
}
