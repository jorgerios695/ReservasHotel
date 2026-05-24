using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Infrastructure.Persistence.Context;

namespace PruebaTecnica.Infrastructure.Persistence.Seeders;

public static class DataSeeder
{
    public static async Task SeedAsync(ReservasDbContext context, RoleManager<AppRole> roleManager)
    {
        await SeedRolesAsync(roleManager);

        // Siempre actualizar fechas de temporadas al año actual (evita que venzan)
        await EnsureTemporadaYearAsync(context);

        if (await context.Sedes.AnyAsync())
        {
            // Patch para instalaciones existentes sin Habitaciones
            if (!await context.Habitaciones.AnyAsync())
                await SeedHabitacionesAsync(context);
            return;
        }

        // ── Sedes Recreativas ──────────────────────────────────────────
        var villeta      = Sede("Villeta",                   "Villeta",              TipoSede.SedeRecreativa, 32);
        var placer       = Sede("El Placer",                 "Fusagasugá",           TipoSede.SedeRecreativa, 34);
        var chinchina    = Sede("Gonzalo Morante",           "Chinchiná",            TipoSede.SedeRecreativa, 30);
        var palmira      = Sede("Tablones",                  "Palmira",              TipoSede.SedeRecreativa, 24);
        var santafe      = Sede("Manguruma",                 "Santa fe de Antioquia",TipoSede.SedeRecreativa, 46);
        var bogota       = Sede("Federman",                  "Bogotá",               TipoSede.SedeRecreativa, 8);
        var medellin     = Sede("Suramericana",              "Medellín",             TipoSede.Apartamento,    5);
        var santaMarta   = Sede("El Rodadero",               "Santa Marta",          TipoSede.Apartamento,    20);

        await context.Sedes.AddRangeAsync(villeta, placer, chinchina, palmira, santafe, bogota, medellin, santaMarta);
        await context.SaveChangesAsync();

        // ── Alojamientos ──────────────────────────────────────────────
        // Villeta: 8 habitaciones
        for (int i = 1; i <= 8; i++)
            await context.Alojamientos.AddAsync(Alojamiento($"Habitación {i}", i, villeta.Id, TipoAlojamiento.Habitacion, 4,
                "Cama doble + camarote, baño, nevera, TV, terraza"));

        // Fusagasugá: 4 alojamientos + 4 cabañas
        for (int i = 1; i <= 4; i++)
            await context.Alojamientos.AddAsync(Alojamiento($"Alojamiento {i}", i, placer.Id, TipoAlojamiento.Habitacion, i == 2 ? 6 : 4,
                "2 habitaciones, baño, TV"));
        for (int i = 5; i <= 8; i++)
            await context.Alojamientos.AddAsync(Alojamiento($"Cabaña {i}", i, placer.Id, TipoAlojamiento.Cabaña, 4,
                "Sala, sofá-cama, habitación, cocineta, terraza"));

        // Chinchiná
        foreach (var n in new[] { 1, 2, 3, 4, 5, 6 })
            await context.Alojamientos.AddAsync(Alojamiento($"Alojamiento {n}", n, chinchina.Id, TipoAlojamiento.Habitacion, 5, ""));

        // Palmira
        for (int i = 1; i <= 4; i++)
            await context.Alojamientos.AddAsync(Alojamiento($"Alojamiento {i}", i, palmira.Id, TipoAlojamiento.Habitacion, i <= 2 ? 4 : 8, ""));

        // Santafé de Antioquia
        for (int i = 1; i <= 11; i++)
            await context.Alojamientos.AddAsync(Alojamiento($"Alojamiento {i}", i, santafe.Id, i <= 3 ? TipoAlojamiento.Habitacion : TipoAlojamiento.Cabaña, 4, ""));

        // Bogotá: 4 habitaciones
        for (int i = 1; i <= 4; i++)
            await context.Alojamientos.AddAsync(Alojamiento($"Habitación {i}", i, bogota.Id, TipoAlojamiento.Habitacion, 2, ""));

        // Medellín: 5 habitaciones
        await context.Alojamientos.AddAsync(Alojamiento("Habitación 1", 1, medellin.Id, TipoAlojamiento.Apartamento, 2, "2 camas sencillas, baño privado"));
        await context.Alojamientos.AddAsync(Alojamiento("Habitación 2", 2, medellin.Id, TipoAlojamiento.Apartamento, 2, "2 camas sencillas"));
        await context.Alojamientos.AddAsync(Alojamiento("Habitación 3", 3, medellin.Id, TipoAlojamiento.Apartamento, 2, "2 camas sencillas"));
        await context.Alojamientos.AddAsync(Alojamiento("Habitación 4", 4, medellin.Id, TipoAlojamiento.Apartamento, 2, "2 camas sencillas"));
        await context.Alojamientos.AddAsync(Alojamiento("Habitación 5", 5, medellin.Id, TipoAlojamiento.Apartamento, 1, "1 cama sencilla, baño privado"));

        // Santa Marta: 3 apartamentos
        await context.Alojamientos.AddAsync(Alojamiento("Apartamento 202", 202, santaMarta.Id, TipoAlojamiento.Apartamento, 8, "Sala-comedor, cocina, 2 baños, 3 habitaciones, parqueo"));
        await context.Alojamientos.AddAsync(Alojamiento("Apartamento 301", 301, santaMarta.Id, TipoAlojamiento.Apartamento, 6, "Sala-comedor, cocina, 1 baño, 2 habitaciones, parqueo"));
        await context.Alojamientos.AddAsync(Alojamiento("Apartamento 401", 401, santaMarta.Id, TipoAlojamiento.Apartamento, 6, "Sala-comedor, cocina, 1 baño, 2 habitaciones, parqueo"));

        await context.SaveChangesAsync();

        // ── Habitaciones ──────────────────────────────────────────────
        await SeedHabitacionesAsync(context);

        // ── Temporadas ────────────────────────────────────────────────
        int year = DateTime.Today.Year;
        var temporadaBaja = new Temporada
        {
            Nombre      = "Baja Temporada",
            Tipo        = TipoTemporada.Baja,
            FechaInicio = new DateTime(year, 1, 1),
            FechaFin    = new DateTime(year, 12, 31),
            CreatedAt   = DateTime.UtcNow
        };
        var temporadaAlta = new Temporada
        {
            Nombre      = "Alta Temporada",
            Tipo        = TipoTemporada.Alta,
            FechaInicio = new DateTime(year, 6, 15),
            FechaFin    = new DateTime(year, 8, 15),
            CreatedAt   = DateTime.UtcNow
        };
        var temporadaEspecial = new Temporada
        {
            Nombre      = "Tarifa Especial Lun-Jue",
            Tipo        = TipoTemporada.Especial,
            FechaInicio = new DateTime(year, 1, 1),
            FechaFin    = new DateTime(year, 12, 31),
            CreatedAt   = DateTime.UtcNow
        };

        await context.Temporadas.AddRangeAsync(temporadaBaja, temporadaAlta, temporadaEspecial);
        await context.SaveChangesAsync();

        // ── Tarifas ───────────────────────────────────────────────────
        var sedesRecreativas = new[] { villeta, placer, chinchina, palmira, santafe };
        var alojamientosSedes = await context.Alojamientos
            .Where(a => sedesRecreativas.Select(s => s.Id).Contains(a.SedeId))
            .ToListAsync();

        foreach (var aloj in alojamientosSedes)
        {
            // Tarifa normal: 1 habitación $70k / 2 habitaciones $90k — para temporadas baja y alta
            var precio = aloj.TipoAlojamiento == TipoAlojamiento.Cabaña ? 90_000m : 70_000m;
            foreach (var temp in new[] { temporadaBaja, temporadaAlta })
            {
                await context.Tarifas.AddAsync(Tarifa(aloj.SedeId, aloj.Id, temp.Id, 1, 4, precio, 16_000m));
            }
            // Tarifa especial Lun-Jue
            var precioEsp = aloj.TipoAlojamiento == TipoAlojamiento.Cabaña ? 37_000m : 27_000m;
            await context.Tarifas.AddAsync(Tarifa(aloj.SedeId, aloj.Id, temporadaEspecial.Id, 1, 4, precioEsp, 11_000m));
        }

        // Medellín: $63k 1 persona, $75k 2 personas
        var medAloj = await context.Alojamientos.Where(a => a.SedeId == medellin.Id).ToListAsync();
        foreach (var aloj in medAloj)
        {
            await context.Tarifas.AddAsync(Tarifa(medellin.Id, aloj.Id, temporadaBaja.Id, 1, 1, 63_000m, 0m));
            await context.Tarifas.AddAsync(Tarifa(medellin.Id, aloj.Id, temporadaBaja.Id, 2, 2, 75_000m, 0m));
        }

        // Santa Marta: por apartamento y temporada
        var smAloj = await context.Alojamientos.Where(a => a.SedeId == santaMarta.Id).ToListAsync();
        foreach (var aloj in smAloj)
        {
            bool es202 = aloj.Numero == 202;
            await context.Tarifas.AddAsync(Tarifa(santaMarta.Id, aloj.Id, temporadaBaja.Id, 1, es202 ? 8 : 6, es202 ? 103_000m : 89_000m, 0m));
            await context.Tarifas.AddAsync(Tarifa(santaMarta.Id, aloj.Id, temporadaAlta.Id, 1, es202 ? 8 : 6, es202 ? 143_000m : 124_000m, 0m));
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(RoleManager<AppRole> roleManager)
    {
        foreach (var role in new[] { "Administrador", "Cliente" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new AppRole { Name = role });
        }
    }

    private static async Task EnsureTemporadaYearAsync(ReservasDbContext context)
    {
        var temporadas = await context.Temporadas.ToListAsync();
        if (!temporadas.Any()) return;

        int year = DateTime.Today.Year;
        bool changed = false;

        foreach (var t in temporadas)
        {
            if (t.FechaFin.Year < year)
            {
                t.FechaInicio = new DateTime(year, t.FechaInicio.Month, t.FechaInicio.Day);
                t.FechaFin    = new DateTime(year, t.FechaFin.Month,    t.FechaFin.Day);
                changed = true;
            }
        }

        if (changed)
            await context.SaveChangesAsync();
    }

    private static Sede Sede(string nombre, string ciudad, TipoSede tipo, int capacidad) => new()
    {
        Nombre          = nombre,
        Ciudad          = ciudad,
        TipoSede        = tipo,
        CapacidadMaxima = capacidad,
        Descripcion     = $"Sede {nombre} ubicada en {ciudad}.",
        CreatedAt       = DateTime.UtcNow
    };

    private static Alojamiento Alojamiento(string nombre, int numero, int sedeId, TipoAlojamiento tipo, int capacidad, string descripcion) => new()
    {
        Nombre          = nombre,
        Numero          = numero,
        SedeId          = sedeId,
        TipoAlojamiento = tipo,
        CapacidadMaxima = capacidad,
        Descripcion     = descripcion,
        CreatedAt       = DateTime.UtcNow
    };

    private static Tarifa Tarifa(int sedeId, int alojId, int tempId, int min, int max, decimal precio, decimal adicional) => new()
    {
        SedeId                = sedeId,
        AlojamientoId         = alojId,
        TemporadaId           = tempId,
        NumeroPersonasMin     = min,
        NumeroPersonasMax     = max,
        PrecioNoche           = precio,
        PrecioPersonaAdicional = adicional,
        CreatedAt             = DateTime.UtcNow
    };

    // ── Habitaciones ─────────────────────────────────────────────────────────
    // Carga los alojamientos por sede y crea las habitaciones según el PDF.
    // Funciona tanto en instalación nueva como en patch de BD existente.
    private static async Task SeedHabitacionesAsync(ReservasDbContext context)
    {
        var sedes = await context.Sedes
            .Include(s => s.Alojamientos)
            .ToListAsync();

        var habitaciones = new List<Habitacion>();

        foreach (var sede in sedes)
        {
            var byNum = sede.Alojamientos.ToDictionary(a => a.Numero);

            switch (sede.Nombre)
            {
                // ── Villeta ──────────────────────────────────────────────
                // 8 alojamientos, cada uno = 1 habitación (cama doble + camarote, 4 personas)
                case "Villeta":
                    foreach (var aloj in sede.Alojamientos)
                        habitaciones.Add(Hab("Habitación 1", 1, aloj.Id, 4,
                            "Cama doble y camarote, baño, nevera, TV, terraza cubierta"));
                    break;

                // ── El Placer (Fusagasugá) ───────────────────────────────
                // Aloj 1: 2 hab | Aloj 2: 2 hab | Aloj 3: 1 hab | Aloj 4: 2 hab
                // Cabañas 5-8: 1 hab c/u
                case "El Placer":
                    if (byNum.TryGetValue(1, out var p1))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, p1.Id, 3, "Cama doble y cama sencilla"));
                        habitaciones.Add(Hab("Habitación 2", 2, p1.Id, 1, "Cama sencilla"));
                    }
                    if (byNum.TryGetValue(2, out var p2))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, p2.Id, 2, "Cama doble"));
                        habitaciones.Add(Hab("Habitación 2", 2, p2.Id, 4, "4 camas sencillas"));
                    }
                    if (byNum.TryGetValue(3, out var p3))
                        habitaciones.Add(Hab("Habitación 1", 1, p3.Id, 4, "Cama doble y 2 camas sencillas"));
                    if (byNum.TryGetValue(4, out var p4))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, p4.Id, 3, "Cama doble y cama sencilla"));
                        habitaciones.Add(Hab("Habitación 2", 2, p4.Id, 1, "Cama sencilla"));
                    }
                    foreach (var c in sede.Alojamientos.Where(a => a.Numero >= 5))
                        habitaciones.Add(Hab("Habitación 1", 1, c.Id, 4,
                            "Sala sofá-cama, habitación cama doble + cama sencilla, cocineta equipada, terraza"));
                    break;

                // ── Gonzalo Morante (Chinchiná) ──────────────────────────
                // Aloj 1: 2 hab | Aloj 2: 2 hab | Aloj 3 (CabA): 2 hab
                // Aloj 4: 1 hab | Aloj 5,6 (CabB): 1 hab c/u
                case "Gonzalo Morante":
                    if (byNum.TryGetValue(1, out var g1))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, g1.Id, 4, "2 camas sencillas + 2 adicionales"));
                        habitaciones.Add(Hab("Habitación 2", 2, g1.Id, 3, "Cama doble y cama sencilla"));
                    }
                    if (byNum.TryGetValue(2, out var g2))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, g2.Id, 4, "Cama doble + auxiliar doble"));
                        habitaciones.Add(Hab("Habitación 2", 2, g2.Id, 4, "2 camas sencillas + 2 auxiliares"));
                    }
                    if (byNum.TryGetValue(3, out var g3))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, g3.Id, 2, "Cama doble"));
                        habitaciones.Add(Hab("Habitación 2", 2, g3.Id, 4, "2 camas sencillas + 2 auxiliares"));
                    }
                    if (byNum.TryGetValue(4, out var g4))
                        habitaciones.Add(Hab("Habitación 1", 1, g4.Id, 3, "Cama doble y cama sencilla"));
                    if (byNum.TryGetValue(5, out var g5))
                        habitaciones.Add(Hab("Habitación 1", 1, g5.Id, 3, "Cama doble y cama sencilla"));
                    if (byNum.TryGetValue(6, out var g6))
                        habitaciones.Add(Hab("Habitación 1", 1, g6.Id, 3, "Cama doble y cama sencilla"));
                    break;

                // ── Tablones (Palmira) ───────────────────────────────────
                // Aloj 1,2: 1 hab | Aloj 3,4: 2 hab c/u
                case "Tablones":
                    if (byNum.TryGetValue(1, out var ta1))
                        habitaciones.Add(Hab("Habitación 1", 1, ta1.Id, 4, "Cama doble y camarote, TV, baño, cocineta"));
                    if (byNum.TryGetValue(2, out var ta2))
                        habitaciones.Add(Hab("Habitación 1", 1, ta2.Id, 4, "Cama doble y camarote, TV, baño, cocineta"));
                    if (byNum.TryGetValue(3, out var ta3))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, ta3.Id, 4, "Cama doble y camarote"));
                        habitaciones.Add(Hab("Habitación 2", 2, ta3.Id, 4, "2 camarotes"));
                    }
                    if (byNum.TryGetValue(4, out var ta4))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, ta4.Id, 4, "Cama doble y camarote"));
                        habitaciones.Add(Hab("Habitación 2", 2, ta4.Id, 4, "2 camarotes"));
                    }
                    break;

                // ── Manguruma (Santafé de Antioquia) ────────────────────
                // Aloj 1-3: 1 hab c/u | Aloj 4-11 Bloque Nuevo: 1 hab c/u
                case "Manguruma":
                    if (byNum.TryGetValue(1, out var sf1))
                        habitaciones.Add(Hab("Habitación 1", 1, sf1.Id, 4,
                            "Cama doble y camarote, baño, terraza, TV"));
                    if (byNum.TryGetValue(2, out var sf2))
                        habitaciones.Add(Hab("Habitación 1", 1, sf2.Id, 5,
                            "Cama doble, camarote y sofá-cama, baño, terraza, TV"));
                    if (byNum.TryGetValue(3, out var sf3))
                        habitaciones.Add(Hab("Habitación 1", 1, sf3.Id, 5,
                            "Cama doble, camarote y sofá-cama, baño, terraza, TV"));
                    foreach (var aloj in sede.Alojamientos.Where(a => a.Numero >= 4))
                        habitaciones.Add(Hab("Habitación 1", 1, aloj.Id, 4,
                            "2 camas gemelas y camarote, baño, terraza-comedor, cocina, nevera, TV"));
                    break;

                // ── Federman (Bogotá) ────────────────────────────────────
                // 4 habitaciones para alojamiento de asociados
                case "Federman":
                    foreach (var aloj in sede.Alojamientos)
                        habitaciones.Add(Hab("Habitación 1", 1, aloj.Id, 2, "Habitación con alcoba"));
                    break;

                // ── Suramericana (Medellín) ──────────────────────────────
                // 5 habitaciones independientes, cada alojamiento = 1 habitación
                case "Suramericana":
                    foreach (var aloj in sede.Alojamientos)
                        habitaciones.Add(Hab("Habitación 1", 1, aloj.Id,
                            aloj.CapacidadMaxima, aloj.Descripcion));
                    break;

                // ── El Rodadero (Santa Marta) ────────────────────────────
                // Apto 202: 3 hab | Apto 301: 2 hab | Apto 401: 2 hab
                case "El Rodadero":
                    if (byNum.TryGetValue(202, out var sm202))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, sm202.Id, 3, "Primera habitación"));
                        habitaciones.Add(Hab("Habitación 2", 2, sm202.Id, 3, "Segunda habitación"));
                        habitaciones.Add(Hab("Habitación 3", 3, sm202.Id, 2, "Tercera habitación"));
                    }
                    if (byNum.TryGetValue(301, out var sm301))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, sm301.Id, 3, "Primera habitación"));
                        habitaciones.Add(Hab("Habitación 2", 2, sm301.Id, 3, "Segunda habitación"));
                    }
                    if (byNum.TryGetValue(401, out var sm401))
                    {
                        habitaciones.Add(Hab("Habitación 1", 1, sm401.Id, 3, "Primera habitación"));
                        habitaciones.Add(Hab("Habitación 2", 2, sm401.Id, 3, "Segunda habitación"));
                    }
                    break;
            }
        }

        await context.Habitaciones.AddRangeAsync(habitaciones);
        await context.SaveChangesAsync();
    }

    private static Habitacion Hab(string nombre, int numero, int alojamientoId, int capacidad, string descripcion) => new()
    {
        Nombre            = nombre,
        Numero            = numero,
        AlojamientoId     = alojamientoId,
        CapacidadPersonas = capacidad,
        Descripcion       = descripcion,
        CreatedAt         = DateTime.UtcNow,
        IsActive          = true
    };
}
