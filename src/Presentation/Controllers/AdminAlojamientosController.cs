using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Create;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Toggle;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Update;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;
using PruebaTecnica.Application.Features.Admin.Sedes.Queries;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Presentation.ViewModels.Admin;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminAlojamientosController : Controller
{
    private readonly IMediator _mediator;

    public AdminAlojamientosController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index(int? sedeId, int pageNumber = 1, int pageSize = 10)
    {
        var paginado = await _mediator.Send(new GetAllAlojamientosAdminQuery
        {
            SedeId     = sedeId,
            PageNumber = pageNumber,
            PageSize   = pageSize
        });

        var sedes = await _mediator.Send(new GetAllSedesAdminQuery());

        return View(new AlojamientosIndexVm
        {
            Paginado = paginado,
            Sedes    = sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre).ToList(),
            SedeId   = sedeId,
            PageSize = pageSize
        });
    }

    public async Task<IActionResult> Create()
    {
        var sedes = await _mediator.Send(new GetAllSedesAdminQuery());
        return View(new AlojamientoFormVm
        {
            Sedes = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre")
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAlojamientoCommand cmd)
    {
        if (!ModelState.IsValid)
        {
            var sedes = await _mediator.Send(new GetAllSedesAdminQuery());
            return View(new AlojamientoFormVm
            {
                Nombre          = cmd.Nombre,
                Numero          = cmd.Numero,
                Descripcion     = cmd.Descripcion,
                TipoAlojamiento = cmd.TipoAlojamiento,
                CapacidadMaxima = cmd.CapacidadMaxima,
                SedeId          = cmd.SedeId,
                Sedes           = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre", cmd.SedeId)
            });
        }

        await _mediator.Send(cmd);
        TempData["Success"] = "Alojamiento creado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var dto   = await _mediator.Send(new GetAlojamientoByIdAdminQuery { Id = id });
            var sedes = await _mediator.Send(new GetAllSedesAdminQuery());

            return View(new AlojamientoFormVm
            {
                Id              = dto.Id,
                Nombre          = dto.Nombre,
                Numero          = dto.Numero,
                Descripcion     = dto.Descripcion,
                TipoAlojamiento = dto.TipoAlojamiento,
                CapacidadMaxima = dto.CapacidadMaxima,
                SedeId          = dto.SedeId,
                Sedes           = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre", dto.SedeId)
            });
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateAlojamientoCommand cmd)
    {
        if (!ModelState.IsValid)
        {
            var sedes = await _mediator.Send(new GetAllSedesAdminQuery());
            return View(new AlojamientoFormVm
            {
                Id              = cmd.Id,
                Nombre          = cmd.Nombre,
                Numero          = cmd.Numero,
                Descripcion     = cmd.Descripcion,
                TipoAlojamiento = cmd.TipoAlojamiento,
                CapacidadMaxima = cmd.CapacidadMaxima,
                SedeId          = cmd.SedeId,
                Sedes           = new SelectList(sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre), "Id", "Nombre", cmd.SedeId)
            });
        }

        await _mediator.Send(cmd);
        TempData["Success"] = "Alojamiento actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await _mediator.Send(new ToggleAlojamientoCommand { Id = id });
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<JsonResult> GetAlojamientosPorSede(int sedeId)
    {
        var lista = await _mediator.Send(new GetAlojamientosPorSedeQuery { SedeId = sedeId });
        return Json(lista.Select(a => new { a.Id, a.Nombre }));
    }
}
