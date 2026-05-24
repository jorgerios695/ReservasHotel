using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Configurations;

public class LogReservaConfiguration : IEntityTypeConfiguration<LogReserva>
{
    public void Configure(EntityTypeBuilder<LogReserva> builder)
    {
        builder.ToTable("LogReservas", "AUD");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Accion)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.TotalCalculado)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Observacion)
            .HasMaxLength(300);

        builder.Property(x => x.FechaAccion)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.Reserva)
            .WithMany()
            .HasForeignKey(x => x.ReservaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
