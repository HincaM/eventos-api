using Eventos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eventos.Infrastructure.Persistence.Configurations;

public class EventoConfiguration : IEntityTypeConfiguration<Evento>
{
    public void Configure(EntityTypeBuilder<Evento> builder)
    {
        builder.ToTable("Eventos");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Titulo).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Descripcion).IsRequired().HasMaxLength(500);
        builder.Property(e => e.VenueId).IsRequired();
        builder.Property(e => e.CapacidadMaxima).IsRequired();
        builder.Property(e => e.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(e => e.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.Property(e => e.FechaInicio).IsRequired();
        builder.Property(e => e.FechaFin).IsRequired();
        builder.Property(e => e.Precio).HasColumnType("decimal(18,2)").IsRequired();

        builder.HasOne<Venue>().WithMany().HasForeignKey(e => e.VenueId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => e.VenueId);
    }
}
