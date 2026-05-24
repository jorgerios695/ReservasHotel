using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;

namespace PruebaTecnica.Application.Common.Services;

public interface IReservaQueryService
{
    Task<IEnumerable<HabitacionDisponibleDto>> GetHabitacionesDisponiblesAsync(
        DateTime fechaInicio, DateTime fechaFin);

    Task<IEnumerable<HabitacionDisponibleDto>> GetHabitacionesDisponiblesPorPersonasAsync(
        DateTime fechaInicio, DateTime fechaFin, int numPersonas);

    Task<IEnumerable<TarifaDto>> GetTarifasAsync(
        int? sedeId, int? temporadaId, int? numPersonas, int? alojamientoId);

    Task<CalculoTarifaDto?> CalcularTarifaAsync(
        int sedeId, int alojamientoId, int numHabitaciones,
        int numPersonas, DateTime fechaInicio, DateTime fechaFin);
}
