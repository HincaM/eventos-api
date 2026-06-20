using Eventos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eventos.Infrastructure.Persistence.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.EventoId).IsRequired();
        builder.Property(r => r.Cantidad).IsRequired();
        builder.Property(r => r.NombreComprador).IsRequired().HasMaxLength(150);
        builder.Property(r => r.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(r => r.FechaReserva).IsRequired();
        builder.Property(r => r.EsPerdida).IsRequired();

        builder.Property(r => r.EmailComprador).HasMaxLength(256).IsRequired();

        builder.Property(r => r.CodigoReserva).HasMaxLength(9);

        builder.HasIndex(r => r.CodigoReserva).IsUnique().HasFilter("[CodigoReserva] IS NOT NULL");
        builder.HasIndex(r => r.EventoId);

        builder.HasOne<Evento>().WithMany().HasForeignKey(r => r.EventoId).OnDelete(DeleteBehavior.Restrict);
    }
}
