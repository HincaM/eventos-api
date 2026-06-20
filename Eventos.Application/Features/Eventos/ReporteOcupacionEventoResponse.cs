namespace Eventos.Application.Features.Eventos;

public sealed record ReporteOcupacionEventoResponse(
    Guid EventoId,
    int EntradasVendidas,
    int EntradasDisponibles,
    decimal PorcentajeOcupacion,
    decimal Ingresos,
    string Estado);
