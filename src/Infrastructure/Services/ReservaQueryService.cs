using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;

namespace PruebaTecnica.Infrastructure.Services;

public class ReservaQueryService : IReservaQueryService
{
    private readonly string _connectionString;

    public ReservaQueryService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<IEnumerable<HabitacionDisponibleDto>> GetHabitacionesDisponiblesAsync(
        DateTime fechaInicio, DateTime fechaFin)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<HabitacionDisponibleDto>(
            "sp_HabitacionesDisponibles",
            new { FechaInicio = fechaInicio.Date, FechaFin = fechaFin.Date },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<HabitacionDisponibleDto>> GetHabitacionesDisponiblesPorPersonasAsync(
        DateTime fechaInicio, DateTime fechaFin, int numPersonas)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<HabitacionDisponibleDto>(
            "sp_HabitacionesDisponiblesPorPersonas",
            new { FechaInicio = fechaInicio.Date, FechaFin = fechaFin.Date, NumPersonas = numPersonas },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<TarifaDto>> GetTarifasAsync(
        int? sedeId, int? temporadaId, int? numPersonas, int? alojamientoId)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<TarifaDto>(
            "sp_VerTarifas",
            new { SedeId = sedeId, TemporadaId = temporadaId, NumPersonas = numPersonas, AlojamientoId = alojamientoId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<CalculoTarifaDto?> CalcularTarifaAsync(
        int sedeId, int alojamientoId, int numHabitaciones,
        int numPersonas, DateTime fechaInicio, DateTime fechaFin)
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<CalculoTarifaDto>(
            "sp_CalcularTarifa",
            new
            {
                SedeId          = sedeId,
                AlojamientoId   = alojamientoId,
                NumHabitaciones = numHabitaciones,
                NumPersonas     = numPersonas,
                FechaInicio     = fechaInicio.Date,
                FechaFin        = fechaFin.Date
            },
            commandType: CommandType.StoredProcedure);
    }
}
