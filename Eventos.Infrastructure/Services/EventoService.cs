using ErrorOr;
using Eventos.Application.Features.Eventos;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Domain.Errors;
using Eventos.Domain.Services;

namespace Eventos.Infrastructure.Services;

public class EventoService(
    IEventoRepository eventoRepository,
    IVenueRepository venueRepository,
    IReservaRepository reservaRepository,
    IDateTimeProvider dateTimeProvider,
    EventoSolapamientoService solapamientoService) : IEventoService
{
    public async Task<ErrorOr<EventoResponse>> CrearAsync(
        string titulo,
        string descripcion,
        int venueId,
        int capacidadMaxima,
        DateTime fechaInicio,
        DateTime fechaFin,
        decimal precio,
        TipoEvento tipo,
        CancellationToken cancellationToken)
    {
        var venue = await venueRepository.GetByIdAsync(venueId, cancellationToken);
        if (venue is null) return DomainErrors.Venue.NoEncontrado;

        var ahora = dateTimeProvider.Now;

        var precioFinal = precio <= 0 ? 0 : precio;

        var evento = new Evento(
            Guid.NewGuid(), titulo, descripcion, venueId, capacidadMaxima,
            fechaInicio, fechaFin, precioFinal, tipo, EstadoEvento.Activo);

        var eventosDelVenue = await eventoRepository.GetActivosPorVenueAsync(venueId, cancellationToken);
        
        if (solapamientoService.HaySolapamiento(evento, eventosDelVenue))
            return DomainErrors.Evento.SolapamientoDeVenue;

        await eventoRepository.AddAsync(evento, cancellationToken);

        return new EventoResponse(
            evento.Id,
            evento.Titulo,
            evento.Descripcion,
            evento.VenueId,
            evento.CapacidadMaxima,
            evento.FechaInicio,
            evento.FechaFin,
            evento.Precio,
            evento.Tipo.ToString(),
            evento.EstadoActual(ahora).ToString()
            );
    }

    public async Task<ErrorOr<List<EventoResponse>>> ListarAsync(
        EventoFiltro filtro, CancellationToken cancellationToken)
    {
        var ahora = dateTimeProvider.Now;
        var eventos = await eventoRepository.ListAsync(filtro, cancellationToken);

        return eventos.Select(evento => new EventoResponse(
            evento.Id,
            evento.Titulo,
            evento.Descripcion,
            evento.VenueId,
            evento.CapacidadMaxima,
            evento.FechaInicio,
            evento.FechaFin,
            evento.Precio,
            evento.Tipo.ToString(),
            evento.EstadoActual(ahora).ToString()
            )).ToList();
    }

    public async Task<ErrorOr<ReporteOcupacionEventoResponse>> ObtenerReporteOcupacionAsync(
        Guid eventoId, CancellationToken cancellationToken)
    {
        var evento = await eventoRepository.GetByIdAsync(eventoId, cancellationToken);
        if (evento is null)
        {
            return DomainErrors.Evento.NoEncontrado;
        }

        var entradasVendidas = await reservaRepository.GetCantidadConfirmadaAsync(eventoId, cancellationToken);
        var entradasOcupadas = await reservaRepository.GetCantidadOcupadaAsync(eventoId, cancellationToken);
        var entradasDisponibles = evento.CapacidadMaxima - entradasOcupadas;
        var porcentajeOcupacion = evento.CapacidadMaxima > 0
            ? Math.Round((decimal)entradasVendidas / evento.CapacidadMaxima * 100, 2)
            : 0;
        var ingresos = evento.Precio * entradasVendidas;

        return new ReporteOcupacionEventoResponse(
            evento.Id,
            entradasVendidas,
            entradasDisponibles,
            porcentajeOcupacion,
            ingresos,
            evento.EstadoActual(dateTimeProvider.Now).ToString());
    }

}
