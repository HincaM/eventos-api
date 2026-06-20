namespace Eventos.Application.Interfaces.Services;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiraEn) GenerarToken(string username);
}
