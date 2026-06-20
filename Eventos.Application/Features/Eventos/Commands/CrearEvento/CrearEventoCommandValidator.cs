using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using FluentValidation;

namespace Eventos.Application.Features.Eventos.Commands.CrearEvento;

public class CrearEventoCommandValidator : AbstractValidator<CrearEventoCommand>
{
    public CrearEventoCommandValidator(IVenueRepository venueRepository, IDateTimeProvider dateTimeProvider)
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("El titulo es obligatorio.")
            .Length(5, 100).WithMessage("El titulo debe tener entre 5 y 100 caracteres.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripcion es obligatoria.")
            .Length(10, 500).WithMessage("La descripcion debe tener entre 10 y 500 caracteres.");

        RuleFor(x => x.VenueId)
            .GreaterThan(0).WithMessage("El venue es obligatorio.");

        RuleFor(x => x.CapacidadMaxima)
            .GreaterThan(0).WithMessage("La capacidad maxima debe ser mayor a 0.");

        RuleFor(x => x.FechaInicio)
            .Must(fechaInicio => fechaInicio > dateTimeProvider.Now)
            .WithMessage("La fecha de inicio debe ser posterior a la fecha actual.")
            .Must(fechaInicio => !(EsFinDeSemana(fechaInicio) && fechaInicio.Hour >= 22))
            .WithMessage("Los eventos de fin de semana no pueden iniciar a partir de las 22:00.");

        RuleFor(x => x.FechaFin)
            .GreaterThan(x => x.FechaInicio)
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.Precio)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");

        RuleFor(x => x.Tipo)
            .IsInEnum().WithMessage("El tipo de evento no es valido.");

        RuleFor(x => x)
            .CustomAsync(async (command, context, cancellationToken) =>
            {
                if (command.VenueId <= 0 || command.CapacidadMaxima <= 0)
                {
                    return;
                }

                var venue = await venueRepository.GetByIdAsync(command.VenueId, cancellationToken);
                if (venue is not null && command.CapacidadMaxima > venue.Capacidad)
                {
                    context.AddFailure(
                        nameof(CrearEventoCommand.CapacidadMaxima),
                        $"La capacidad máxima no puede superar la capacidad del venue. (Capacidad máxima {venue.Capacidad})");
                }
            });
    }

    private static bool EsFinDeSemana(DateTime fecha) =>
        fecha.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
