using Eventos.Domain.Enums;

namespace Eventos.Application.Interfaces.Repositories;

public sealed record ReservaFiltro(
    Guid? EventoId,
    EstadoReserva? Estado,
    string? NombreComprador);
