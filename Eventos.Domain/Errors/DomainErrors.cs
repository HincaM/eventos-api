using ErrorOr;

namespace Eventos.Domain.Errors;

public static class DomainErrors
{
    public static class Venue
    {
        public static readonly Error NoEncontrado = Error.NotFound(
            "Venue.NoEncontrado", "El venue no existe.");
    }

    public static class Evento
    {
        public static readonly Error NoEncontrado = Error.NotFound(
            "Evento.NoEncontrado", "El evento no existe.");

        public static readonly Error NoActivo = Error.Validation(
            "Evento.NoActivo", "El evento no esta activo.");

        public static readonly Error SolapamientoDeVenue = Error.Conflict(
            "Evento.SolapamientoDeVenue", "El venue ya tiene un evento activo en ese horario.");
    }

    public static class Auth
    {
        public static readonly Error CredencialesInvalidas = Error.Unauthorized(
            "Auth.CredencialesInvalidas", "Usuario o contraseña incorrectos.");
    }

    public static class Reserva
    {
        public static readonly Error NoEncontrada = Error.NotFound(
            "Reserva.NoEncontrada", "La reserva no existe.");

        public static readonly Error NoSePuedeConfirmar = Error.Validation(
            "Reserva.NoSePuedeConfirmar", "La reserva no se puede confirmar en su estado actual.");

        public static readonly Error NoSePuedeCancelar = Error.Validation(
            "Reserva.NoSePuedeCancelar", "La reserva no se puede cancelar en su estado actual.");

        public static readonly Error NoSeEncontroCodigoUnico = Error.Failure(
            "Reserva.NoSeEncontroCodigoUnico", "No se pudo generar un codigo de reserva unico.");
    }
}
