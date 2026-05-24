using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Configurations;

public class TarifaConfiguration : IEntityTypeConfiguration<Tarifa>
{
    public void Configure(EntityTypeBuilder<Tarifa> builder)
    {
        builder.ToTable("Tarifas", "OPE");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NumeroPersonasMin)
            .IsRequired();

        builder.Property(x => x.NumeroPersonasMax)
            .IsRequired();

        builder.Property(x => x.PrecioNoche)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.PrecioPersonaAdicional)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.Sede)
            .WithMany()
            .HasForeignKey(x => x.SedeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Alojamiento)
            .WithMany(x => x.Tarifas)
            .HasForeignKey(x => x.AlojamientoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Temporada)
            .WithMany(x => x.Tarifas)
            .HasForeignKey(x => x.TemporadaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
