using Eventos.Domain.Entities;
using Eventos.Domain.Enums;

namespace Eventos.Domain.Services;

public class EventoSolapamientoService
{
    public bool HaySolapamiento(Evento candidato, IEnumerable<Evento> eventosExistentesDelVenue) =>
        eventosExistentesDelVenue.Any(existente =>
            existente.Estado == EstadoEvento.Activo &&
            existente.Id != candidato.Id &&
            candidato.FechaInicio < existente.FechaFin &&
            existente.FechaInicio < candidato.FechaFin);
}
