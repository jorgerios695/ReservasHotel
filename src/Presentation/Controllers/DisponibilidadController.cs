using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Disponibilidad.Queries.CalcularTarifa;
using PruebaTecnica.Application.Features.Disponibilidad.Queries.GetHabitacionesDisponibles;
using PruebaTecnica.Application.Features.Disponibilidad.Queries.GetTarifas;
using PruebaTecnica.Application.Features.Sedes.Queries.GetAll;
using PruebaTecnica.Core.Exceptions;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize]
public class DisponibilidadController : Controller
{
    private readonly IMediator _mediator;

    public DisponibilidadController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _mediator.Send(new GetAllSedesQuery());
        ViewBag.Sedes = result.Data;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Buscar(DateTime fechaInicio, DateTime fechaFin, int? numPersonas)
    {
        if (fechaInicio == default || fechaFin == default || fechaFin <= fechaInicio)
        {
            TempData["Error"] = "Las fechas no son válidas.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _mediator.Send(new GetHabitacionesDisponiblesQuery
        {
            FechaInicio = fechaInicio,
            FechaFin    = fechaFin,
            NumPersonas = numPersonas
        });

        ViewBag.FechaInicio = fechaInicio.ToString("yyyy-MM-dd");
        ViewBag.FechaFin    = fechaFin.ToString("yyyy-MM-dd");
        ViewBag.NumPersonas = numPersonas;

        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Tarifas(
        int? sedeId, int? alojamientoId, int? numPersonas,
        int pageNumber = 1, int pageSize = 10)
    {
        var result = await _mediator.Send(new GetTarifasQuery
        {
            SedeId        = sedeId,
            AlojamientoId = alojamientoId,
            NumPersonas   = numPersonas,
            PageNumber    = pageNumber,
            PageSize      = pageSize
        });

        var sedes = await _mediator.Send(new GetAllSedesQuery());
        ViewBag.Sedes       = sedes.Data;
        ViewBag.SedeId      = sedeId;
        ViewBag.NumPersonas = numPersonas;
        ViewBag.PageSize    = pageSize;
        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Calcular(
        int sedeId, int alojamientoId, int numHabitaciones, int numPersonas,
        DateTime fechaInicio, DateTime fechaFin)
    {
        try
        {
            var result = await _mediator.Send(new CalcularTarifaQuery
            {
                SedeId          = sedeId,
                AlojamientoId   = alojamientoId,
                NumHabitaciones = numHabitaciones,
                NumPersonas     = numPersonas,
                FechaInicio     = fechaInicio,
                FechaFin        = fechaFin
            });

            return View(result.Data);
        }
        catch (AppValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
