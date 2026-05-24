using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Sedes.Queries.GetAll;
using PruebaTecnica.Application.Features.Sedes.Queries.GetById;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize]
public class SedesController : Controller
{
    private readonly IMediator _mediator;

    public SedesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _mediator.Send(new GetAllSedesQuery());
        return View(result.Data);
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _mediator.Send(new GetSedeByIdQuery { Id = id });
        return View(result.Data);
    }
}
