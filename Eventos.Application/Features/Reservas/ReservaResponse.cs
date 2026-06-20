namespace Eventos.Application.Features.Reservas;

public sealed record ReservaResponse(
    Guid Id,
    Guid EventoId,
    int Cantidad,
    string NombreComprador,
    string EmailComprador,
    string Estado,
    string? CodigoReserva,
    DateTime FechaReserva,
    DateTime? FechaCancelacion);
