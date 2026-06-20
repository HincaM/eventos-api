using Eventos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eventos.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    private static readonly Guid AdminSeedId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    // Hash PBKDF2 (salt.hash en Base64) de la contraseña de desarrollo "Admin123!".
    private const string AdminSeedPasswordHash = "/vLBafDbyTcB8dRUDjjj0w==.lRyAWqWvJkf0Ovbc9y+uHir2lqwixXU6JEAYkqJbMfw=";

    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(100);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);
        builder.HasIndex(u => u.Username).IsUnique();

        builder.HasData(new Usuario(AdminSeedId, "admin", AdminSeedPasswordHash));
    }
}
