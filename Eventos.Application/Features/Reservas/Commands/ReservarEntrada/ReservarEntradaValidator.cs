using System.Text.RegularExpressions;
using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using FluentValidation;

namespace Eventos.Application.Features.Reservas.Commands.ReservarEntrada;

public class ReservarEntradaValidator : AbstractValidator<ReservarEntradaCommand>
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public ReservarEntradaValidator(
        IEventoRepository eventoRepository,
        IReservaRepository reservaRepository,
        IDateTimeProvider dateTimeProvider)
    {
        RuleFor(x => x.EventoId)
            .NotEmpty().WithMessage("El evento es obligatorio.");

        RuleFor(x => x.Cantidad)
            .GreaterThanOrEqualTo(1).WithMessage("La cantidad debe ser al menos 1.");

        RuleFor(x => x.NombreComprador)
            .NotEmpty().WithMessage("El nombre del comprador es obligatorio.");

        RuleFor(x => x.EmailComprador)
            .NotEmpty().WithMessage("El email del comprador es obligatorio.")
            .Must(email => EmailRegex.IsMatch(email))
            .WithMessage("El email del comprador no tiene un formato valido.")
            .When(x => !string.IsNullOrWhiteSpace(x.EmailComprador));

        RuleFor(x => x)
            .CustomAsync(async (command, context, cancellationToken) =>
            {
                if (command.EventoId == Guid.Empty)
                {
                    return;
                }

                var evento = await eventoRepository.GetByIdAsync(command.EventoId, cancellationToken);
                if (evento is null)
                {
                    return;
                }

                var horasParaInicio = (evento.FechaInicio - dateTimeProvider.Now).TotalHours;

                if (horasParaInicio < 1)
                {
                    context.AddFailure(
                        nameof(ReservarEntradaCommand.EventoId),
                        "No se pueden reservar entradas con menos de 1 hora de anticipacion al evento.");
                }

                if (command.Cantidad < 1)
                {
                    return;
                }

                if (horasParaInicio < 24 && command.Cantidad > 5)
                {
                    context.AddFailure(
                        nameof(ReservarEntradaCommand.Cantidad),
                        "Faltando menos de 24 horas para el evento, no se pueden reservar mas de 5 entradas.");
                }

                if (evento.Precio > 100 && command.Cantidad > 10)
                {
                    context.AddFailure(
                        nameof(ReservarEntradaCommand.Cantidad),
                        "Para eventos con precio mayor a 100, no se pueden reservar mas de 10 entradas.");
                }

                var entradasOcupadas = await reservaRepository.GetCantidadOcupadaAsync(command.EventoId, cancellationToken);
                var entradasDisponibles = evento.CapacidadMaxima - entradasOcupadas;

                if (command.Cantidad > entradasDisponibles)
                {
                    context.AddFailure(
                        nameof(ReservarEntradaCommand.Cantidad),
                        "No hay suficientes entradas disponibles para este evento.");
                }
            });
    }
}
