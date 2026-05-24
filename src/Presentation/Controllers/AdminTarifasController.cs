using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;
using PruebaTecnica.Application.Features.Admin.Sedes.Queries;
using PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Create;
using PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Toggle;
using PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Update;
using PruebaTecnica.Application.Features.Admin.Tarifas.Queries;
using PruebaTecnica.Application.Features.Admin.Temporadas.Queries;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Presentation.ViewModels.Admin;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminTarifasController : Controller
{
    private readonly IMediator _mediator;

    public AdminTarifasController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index(int? sedeId, int pageNumber = 1, int pageSize = 10)
    {
        var paginado = await _mediator.Send(new GetAllTarifasAdminQuery
        {
            SedeId     = sedeId,
            PageNumber = pageNumber,
            PageSize   = pageSize
        });

        var sedes = await _mediator.Send(new GetAllSedesAdminQuery());

        return View(new TarifasIndexVm
        {
            Paginado = paginado,
            Sedes    = sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre).ToList(),
            SedeId   = sedeId,
            PageSize = pageSize
        });
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildEmptyFormVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTarifaCommand cmd)
    {
        if (!ModelState.IsValid)
            return View(await BuildFormVmFromCreate(cmd));

        await _mediator.Send(cmd);
        TempData["Success"] = "Tarifa creada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var dto = await _mediator.Send(new GetTarifaByIdAdminQuery { Id = id });
            return View(await BuildFormVmFromDto(dto));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateTarifaCommand cmd)
    {
        if (!ModelState.IsValid)
            return View(await BuildFormVmFromUpdate(cmd));

        await _mediator.Send(cmd);
        TempData["Success"] = "Tarifa actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await _mediator.Send(new ToggleTarifaCommand { Id = id });
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<JsonResult> GetAlojamientosPorSede(int sedeId)
    {
        var lista = await _mediator.Send(new GetAlojamientosPorSedeQuery { SedeId = sedeId });
        return Json(lista.Select(a => new { a.Id, a.Nombre }));
    }

    private async Task<TarifaFormVm> BuildEmptyFormVm()
    {
        var sedes      = await _mediator.Send(new GetAllSedesAdminQuery());
        var temporadas = await _mediator.Send(new GetAllTemporadasAdminQuery());

        return new TarifaFormVm
        {
            Sedes        = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre"),
            Alojamientos = new SelectList(Enumerable.Empty<object>()),
            Temporadas   = new SelectList(temporadas.Where(t => t.IsActive).OrderBy(t => t.Nombre), "Id", "Nombre")
        };
    }

    private async Task<TarifaFormVm> BuildFormVmFromCreate(CreateTarifaCommand cmd)
    {
        var sedes      = await _mediator.Send(new GetAllSedesAdminQuery());
        var temporadas = await _mediator.Send(new GetAllTemporadasAdminQuery());
        var alojamientos = cmd.SedeId > 0
            ? await _mediator.Send(new GetAlojamientosPorSedeQuery { SedeId = cmd.SedeId })
            : new System.Collections.Generic.List<Application.Features.Admin.Alojamientos.Dtos.AlojamientoSelectDto>();

        return new TarifaFormVm
        {
            SedeId                 = cmd.SedeId,
            AlojamientoId          = cmd.AlojamientoId,
            TemporadaId            = cmd.TemporadaId,
            NumeroPersonasMin      = cmd.NumeroPersonasMin,
            NumeroPersonasMax      = cmd.NumeroPersonasMax,
            PrecioNoche            = cmd.PrecioNoche,
            PrecioPersonaAdicional = cmd.PrecioPersonaAdicional,
            Sedes        = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre", cmd.SedeId),
            Alojamientos = new SelectList(alojamientos, "Id", "Nombre", cmd.AlojamientoId),
            Temporadas   = new SelectList(temporadas.Where(t => t.IsActive).OrderBy(t => t.Nombre), "Id", "Nombre", cmd.TemporadaId)
        };
    }

    private async Task<TarifaFormVm> BuildFormVmFromDto(Application.Features.Admin.Tarifas.Dtos.TarifaAdminDto dto)
    {
        var sedes      = await _mediator.Send(new GetAllSedesAdminQuery());
        var temporadas = await _mediator.Send(new GetAllTemporadasAdminQuery());
        var alojamientos = await _mediator.Send(new GetAlojamientosPorSedeQuery { SedeId = dto.SedeId });

        return new TarifaFormVm
        {
            Id                     = dto.Id,
            SedeId                 = dto.SedeId,
            AlojamientoId          = dto.AlojamientoId,
            TemporadaId            = dto.TemporadaId,
            NumeroPersonasMin      = dto.NumeroPersonasMin,
            NumeroPersonasMax      = dto.NumeroPersonasMax,
            PrecioNoche            = dto.PrecioNoche,
            PrecioPersonaAdicional = dto.PrecioPersonaAdicional,
            Sedes        = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre", dto.SedeId),
            Alojamientos = new SelectList(alojamientos, "Id", "Nombre", dto.AlojamientoId),
            Temporadas   = new SelectList(temporadas.Where(t => t.IsActive).OrderBy(t => t.Nombre), "Id", "Nombre", dto.TemporadaId)
        };
    }

    private async Task<TarifaFormVm> BuildFormVmFromUpdate(UpdateTarifaCommand cmd)
    {
        var sedes      = await _mediator.Send(new GetAllSedesAdminQuery());
        var temporadas = await _mediator.Send(new GetAllTemporadasAdminQuery());
        var alojamientos = cmd.SedeId > 0
            ? await _mediator.Send(new GetAlojamientosPorSedeQuery { SedeId = cmd.SedeId })
            : new System.Collections.Generic.List<Application.Features.Admin.Alojamientos.Dtos.AlojamientoSelectDto>();

        return new TarifaFormVm
        {
            Id                     = cmd.Id,
            SedeId                 = cmd.SedeId,
            AlojamientoId          = cmd.AlojamientoId,
            TemporadaId            = cmd.TemporadaId,
            NumeroPersonasMin      = cmd.NumeroPersonasMin,
            NumeroPersonasMax      = cmd.NumeroPersonasMax,
            PrecioNoche            = cmd.PrecioNoche,
            PrecioPersonaAdicional = cmd.PrecioPersonaAdicional,
            Sedes        = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre", cmd.SedeId),
            Alojamientos = new SelectList(alojamientos, "Id", "Nombre", cmd.AlojamientoId),
            Temporadas   = new SelectList(temporadas.Where(t => t.IsActive).OrderBy(t => t.Nombre), "Id", "Nombre", cmd.TemporadaId)
        };
    }
}
