using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Configurations;

public class LogAccesoConfiguration : IEntityTypeConfiguration<LogAcceso>
{
    public void Configure(EntityTypeBuilder<LogAcceso> builder)
    {
        builder.ToTable("LogAccesos", "AUD");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.IpAddress)
            .HasMaxLength(45);

        builder.Property(x => x.UserAgent)
            .HasMaxLength(500);

        builder.Property(x => x.MotivoFallo)
            .HasMaxLength(200);

        builder.Property(x => x.FechaHora)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
