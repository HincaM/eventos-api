namespace Eventos.Domain.Entities;

public class Venue
{
    public int Id { get; private init; }
    public string Nombre { get; private init; } = string.Empty;
    public int Capacidad { get; private init; }
    public string Ciudad { get; private init; } = string.Empty;

    private Venue() { }

    public Venue(int id, string nombre, int capacidad, string ciudad)
    {
        Id = id;
        Nombre = nombre;
        Capacidad = capacidad;
        Ciudad = ciudad;
    }
}
