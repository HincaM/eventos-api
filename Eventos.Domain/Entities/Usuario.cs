using Eventos.Domain.Common;

namespace Eventos.Domain.Entities;

public class Usuario : Entity
{
    public string Username { get; private init; } = string.Empty;
    public string PasswordHash { get; private init; } = string.Empty;

    public Usuario(Guid id, string username, string passwordHash) : base(id)
    {
        Username = username;
        PasswordHash = passwordHash;
    }
}
