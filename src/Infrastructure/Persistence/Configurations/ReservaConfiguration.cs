using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas", "OPE");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FechaInicio)
            .IsRequired();

        builder.Property(x => x.FechaFin)
            .IsRequired();

        builder.Property(x => x.NumeroPersonas)
            .IsRequired();

        builder.Property(x => x.TotalCalculado)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Estado)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Alojamiento)
            .WithMany(x => x.Reservas)
            .HasForeignKey(x => x.AlojamientoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Detalles)
            .WithOne(x => x.Reserva)
            .HasForeignKey(x => x.ReservaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
