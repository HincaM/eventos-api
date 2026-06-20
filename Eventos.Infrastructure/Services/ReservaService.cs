using ErrorOr;
using Eventos.Application.Features.Reservas;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Domain.Entities;
using Eventos.Domain.Enums;
using Eventos.Domain.Errors;

namespace Eventos.Infrastructure.Services;

public class ReservaService(
    IReservaRepository reservaRepository,
    IEventoRepository eventoRepository,
    ICodigoReservaGenerator codigoReservaGenerator,
    IDateTimeProvider dateTimeProvider) : IReservaService
{
    private const int MaxIntentosCodigo = 10;

    public async Task<ErrorOr<ReservaResponse>> ReservarAsync(
        Guid eventoId,
        int cantidad,
        string nombreComprador,
        string emailComprador,
        CancellationToken cancellationToken)
    {
        var evento = await eventoRepository.GetByIdAsync(eventoId, cancellationToken);
        if (evento is null)
            return DomainErrors.Evento.NoEncontrado;

        var ahora = dateTimeProvider.Now;

        if (evento.EstadoActual(ahora) != EstadoEventoActual.Activo)
            return DomainErrors.Evento.NoActivo;

        var reserva = new Reserva(
            Guid.NewGuid(), eventoId, cantidad, nombreComprador, emailComprador,
            EstadoReserva.PendientePago, ahora);

        await reservaRepository.AddAsync(reserva, cancellationToken);

        return new ReservaResponse(
            reserva.Id,
            reserva.EventoId,
            reserva.Cantidad,
            reserva.NombreComprador,
            reserva.EmailComprador,
            reserva.Estado.ToString(),
            reserva.CodigoReserva,
            reserva.FechaReserva,
            reserva.FechaCancelacion);
    }

    public async Task<ErrorOr<List<ReservaResponse>>> ListarAsync(ReservaFiltro filtro, CancellationToken cancellationToken)
    {
        var reservas = await reservaRepository.ListAsync(filtro, cancellationToken);

        return reservas.Select(reserva => new ReservaResponse(
            reserva.Id,
            reserva.EventoId,
            reserva.Cantidad,
            reserva.NombreComprador,
            reserva.EmailComprador,
            reserva.Estado.ToString(),
            reserva.CodigoReserva,
            reserva.FechaReserva,
            reserva.FechaCancelacion)).ToList();
    }

    public async Task<ErrorOr<ReservaResponse>> ConfirmarPagoAsync(Guid reservaId, CancellationToken cancellationToken)
    {
        var reserva = await reservaRepository.GetByIdAsync(reservaId, cancellationToken);
        if (reserva is null)
            return DomainErrors.Reserva.NoEncontrada;

        if (reserva.Estado is EstadoReserva.Confirmada or EstadoReserva.Cancelada)
            return DomainErrors.Reserva.NoSePuedeConfirmar;

        var codigoResult = await GenerarCodigoUnicoAsync(cancellationToken);
        if (codigoResult.IsError) 
            return codigoResult.Errors;

        reserva.ConfirmarPago(codigoResult.Value);

        await reservaRepository.UpdateAsync(reserva, cancellationToken);

        return new ReservaResponse(
        reserva.Id,
        reserva.EventoId,
        reserva.Cantidad,
        reserva.NombreComprador,
        reserva.EmailComprador,
        reserva.Estado.ToString(),
        reserva.CodigoReserva,
        reserva.FechaReserva,
        reserva.FechaCancelacion);
    }

    public async Task<ErrorOr<ReservaResponse>> CancelarAsync(Guid reservaId, CancellationToken cancellationToken)
    {
        var reserva = await reservaRepository.GetByIdAsync(reservaId, cancellationToken);
        if (reserva is null)
            return DomainErrors.Reserva.NoEncontrada;

        var evento = await eventoRepository.GetByIdAsync(reserva.EventoId, cancellationToken);
        if (evento is null)
            return DomainErrors.Evento.NoEncontrado;

        if (reserva is { Estado: EstadoReserva.Cancelada or EstadoReserva.Confirmada })
            return DomainErrors.Reserva.NoSePuedeCancelar;

        var ahora = dateTimeProvider.Now;
        var horasParaInicio = (evento.FechaInicio - ahora).TotalHours;
        var esPerdida = reserva.Estado == EstadoReserva.Confirmada && horasParaInicio < 48;

        reserva.Cancelar(ahora, esPerdida);

        await reservaRepository.UpdateAsync(reserva, cancellationToken);

        return new ReservaResponse(
        reserva.Id,
        reserva.EventoId,
        reserva.Cantidad,
        reserva.NombreComprador,
        reserva.EmailComprador,
        reserva.Estado.ToString(),
        reserva.CodigoReserva,
        reserva.FechaReserva,
        reserva.FechaCancelacion);
    }

    private async Task<ErrorOr<string>> GenerarCodigoUnicoAsync(CancellationToken cancellationToken)
    {
        for (var intento = 0; intento < MaxIntentosCodigo; intento++)
        {
            var codigo = codigoReservaGenerator.GenerarCodigo();
            if (!await reservaRepository.ExistsCodigoReservaAsync(codigo, cancellationToken))
            {
                return codigo;
            }
        }

        return DomainErrors.Reserva.NoSeEncontroCodigoUnico;
    }
}
