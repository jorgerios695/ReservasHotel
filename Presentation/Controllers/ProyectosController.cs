namespace Planificacion.Presentation.Controllers;

using Microsoft.AspNetCore.Mvc;
using MediatR;
using Planificacion.Application.Features.Proyectos.Commands.Create;
using Planificacion.Application.Features.Proyectos.Commands.Update;
using Planificacion.Application.Features.Proyectos.Commands.Delete;
using Planificacion.Application.Features.Proyectos.Queries.GetAll;
using Planificacion.Application.Features.Proyectos.Queries.GetById;

public class ProyectosController : Controller
{
    private readonly IMediator _mediator;

    public ProyectosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var proyectos = await _mediator.Send(new GetAllProyectosQuery());
        return View(proyectos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var proyecto = await _mediator.Send(new GetProyectoByIdQuery(id));

        if (proyecto == null)
            return NotFound();

        return View(proyecto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProyectoCommand command)
    {
        if (!ModelState.IsValid)
            return View(command);

        var result = await _mediator.Send(command);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var proyecto = await _mediator.Send(new GetProyectoByIdQuery(id));

        if (proyecto == null)
            return NotFound();

        return View(proyecto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProyectoCommand command)
    {
        command.Id = id;

        if (!ModelState.IsValid)
            return View(command);

        var result = await _mediator.Send(command);

        if (!result.Success)
            ModelState.AddModelError("", result.Message);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteProyectoCommand(id));

        if (!result.Success)
            ModelState.AddModelError("", result.Message);

        return RedirectToAction(nameof(Index));
    }
}
