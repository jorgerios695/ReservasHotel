using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Admin.Sedes.Commands.Create;
using PruebaTecnica.Application.Features.Admin.Sedes.Commands.Toggle;
using PruebaTecnica.Application.Features.Admin.Sedes.Commands.Update;
using PruebaTecnica.Application.Features.Admin.Sedes.Queries;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Presentation.ViewModels.Admin;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminSedesController : Controller
{
    private readonly IMediator _mediator;

    public AdminSedesController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
        => View(await _mediator.Send(new GetAllSedesAdminQuery()));

    public IActionResult Create() => View(new SedeFormVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSedeCommand cmd)
    {
        if (!ModelState.IsValid)
            return View(new SedeFormVm
            {
                Nombre          = cmd.Nombre,
                Ciudad          = cmd.Ciudad,
                Descripcion     = cmd.Descripcion,
                TipoSede        = cmd.TipoSede,
                CapacidadMaxima = cmd.CapacidadMaxima
            });

        await _mediator.Send(cmd);
        TempData["Success"] = "Sede creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var cmd = await _mediator.Send(new GetSedeByIdAdminQuery { Id = id });
            return View(new SedeFormVm
            {
                Id              = cmd.Id,
                Nombre          = cmd.Nombre,
                Ciudad          = cmd.Ciudad,
                Descripcion     = cmd.Descripcion,
                TipoSede        = cmd.TipoSede,
                CapacidadMaxima = cmd.CapacidadMaxima
            });
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateSedeCommand cmd)
    {
        if (!ModelState.IsValid)
            return View(new SedeFormVm
            {
                Id              = cmd.Id,
                Nombre          = cmd.Nombre,
                Ciudad          = cmd.Ciudad,
                Descripcion     = cmd.Descripcion,
                TipoSede        = cmd.TipoSede,
                CapacidadMaxima = cmd.CapacidadMaxima
            });

        await _mediator.Send(cmd);
        TempData["Success"] = "Sede actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await _mediator.Send(new ToggleSedeCommand { Id = id });
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
