using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Create;
using PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Toggle;
using PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Update;
using PruebaTecnica.Application.Features.Admin.Temporadas.Queries;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Presentation.ViewModels.Admin;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminTemporadasController : Controller
{
    private readonly IMediator _mediator;

    public AdminTemporadasController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index()
        => View(await _mediator.Send(new GetAllTemporadasAdminQuery()));

    public IActionResult Create() => View(new TemporadaFormVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTemporadaCommand cmd)
    {
        if (!ModelState.IsValid)
            return View(new TemporadaFormVm
            {
                Nombre      = cmd.Nombre,
                Tipo        = cmd.Tipo,
                FechaInicio = cmd.FechaInicio,
                FechaFin    = cmd.FechaFin
            });

        await _mediator.Send(cmd);
        TempData["Success"] = "Temporada creada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var cmd = await _mediator.Send(new GetTemporadaByIdAdminQuery { Id = id });
            return View(new TemporadaFormVm
            {
                Id          = cmd.Id,
                Nombre      = cmd.Nombre,
                Tipo        = cmd.Tipo,
                FechaInicio = cmd.FechaInicio,
                FechaFin    = cmd.FechaFin
            });
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateTemporadaCommand cmd)
    {
        if (!ModelState.IsValid)
            return View(new TemporadaFormVm
            {
                Id          = cmd.Id,
                Nombre      = cmd.Nombre,
                Tipo        = cmd.Tipo,
                FechaInicio = cmd.FechaInicio,
                FechaFin    = cmd.FechaFin
            });

        await _mediator.Send(cmd);
        TempData["Success"] = "Temporada actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await _mediator.Send(new ToggleTemporadaCommand { Id = id });
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
