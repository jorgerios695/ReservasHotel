using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Configurations;

public class DetalleReservaConfiguration : IEntityTypeConfiguration<DetalleReserva>
{
    public void Configure(EntityTypeBuilder<DetalleReserva> builder)
    {
        builder.ToTable("DetallesReserva", "OPE");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(x => x.Habitacion)
            .WithMany(x => x.DetallesReserva)
            .HasForeignKey(x => x.HabitacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
