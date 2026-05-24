using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Context;

public class ReservasDbContext : IdentityDbContext<AppUser, AppRole, int>, IReservasDbContext
{
    public DbSet<Sede> Sedes { get; set; } = null!;
    public DbSet<Alojamiento> Alojamientos { get; set; } = null!;
    public DbSet<Habitacion> Habitaciones { get; set; } = null!;
    public DbSet<Temporada> Temporadas { get; set; } = null!;
    public DbSet<Tarifa> Tarifas { get; set; } = null!;
    public DbSet<Reserva> Reservas { get; set; } = null!;
    public DbSet<DetalleReserva> DetallesReserva { get; set; } = null!;
    public DbSet<LogAcceso> LogsAcceso { get; set; } = null!;
    public DbSet<LogReserva> LogsReserva { get; set; } = null!;

    public ReservasDbContext(DbContextOptions<ReservasDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Esquemas de tablas Identity ───────────────────────────────
        // AppUser  → SEG.Usuarios  (configurado en AppUserConfiguration)
        // AppRole  → PAR.Roles
        modelBuilder.Entity<AppRole>()
            .ToTable("Roles", "PAR");

        // Tablas de unión y auxiliares de Identity
        modelBuilder.Entity<IdentityUserRole<int>>()
            .ToTable("UsuarioRoles", "SEG");

        modelBuilder.Entity<IdentityUserClaim<int>>()
            .ToTable("UsuarioClaims", "SEG");

        modelBuilder.Entity<IdentityUserLogin<int>>()
            .ToTable("UsuarioLogins", "SEG");

        modelBuilder.Entity<IdentityUserToken<int>>()
            .ToTable("UsuarioTokens", "SEG");

        modelBuilder.Entity<IdentityRoleClaim<int>>()
            .ToTable("RoleClaims", "PAR");

        // ── Configuraciones de entidades propias (Fluent API) ─────────
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
