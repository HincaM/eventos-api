using Eventos.Application.Interfaces.Services;

namespace Eventos.Infrastructure.Services;

public class CodigoReservaGenerator : ICodigoReservaGenerator
{
    public string GenerarCodigo() => $"EV-{Random.Shared.Next(0, 1_000_000):D6}";
}
