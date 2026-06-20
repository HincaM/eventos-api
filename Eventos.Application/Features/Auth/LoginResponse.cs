namespace Eventos.Application.Features.Auth;

public sealed record LoginResponse(string Username, string Token, DateTime ExpiraEn);
