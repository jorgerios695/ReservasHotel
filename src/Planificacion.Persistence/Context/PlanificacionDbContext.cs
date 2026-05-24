namespace Planificacion.Persistence.Context;

using Microsoft.EntityFrameworkCore;
using Planificacion.Core.Entities;

public class PlanificacionDbContext : DbContext
{
    public PlanificacionDbContext(DbContextOptions<PlanificacionDbContext> options)
        : base(options) { }

    public DbSet<Proyecto> Proyectos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }
}
