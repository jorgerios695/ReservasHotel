using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Configurations;

public class AlojamientoConfiguration : IEntityTypeConfiguration<Alojamiento>
{
    public void Configure(EntityTypeBuilder<Alojamiento> builder)
    {
        builder.ToTable("Alojamientos", "OPE");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Numero)
            .IsRequired();

        builder.Property(x => x.Descripcion)
            .HasMaxLength(500);

        builder.Property(x => x.TipoAlojamiento)
            .IsRequired();

        builder.Property(x => x.CapacidadMaxima)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasMany(x => x.Habitaciones)
            .WithOne(x => x.Alojamiento)
            .HasForeignKey(x => x.AlojamientoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Tarifas)
            .WithOne(x => x.Alojamiento)
            .HasForeignKey(x => x.AlojamientoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Reservas)
            .WithOne(x => x.Alojamiento)
            .HasForeignKey(x => x.AlojamientoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
