using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Reservas.Commands.Cancel;
using PruebaTecnica.Application.Features.Reservas.Commands.Create;
using PruebaTecnica.Application.Features.Reservas.Queries.GetById;
using PruebaTecnica.Application.Features.Reservas.Queries.GetByUsuario;
using PruebaTecnica.Application.Features.Sedes.Queries.GetAll;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize]
public class ReservasController : Controller
{
    private readonly IMediator _mediator;
    private readonly UserManager<AppUser> _userManager;

    public ReservasController(IMediator mediator, UserManager<AppUser> userManager)
    {
        _mediator    = mediator;
        _userManager = userManager;
    }

    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

    public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10)
    {
        var result = await _mediator.Send(new GetReservasByUsuarioQuery
        {
            UsuarioId  = UsuarioId,
            PageNumber = pageNumber,
            PageSize   = pageSize
        });
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _mediator.Send(new GetReservaByIdQuery { Id = id, UsuarioId = UsuarioId });
        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? alojamientoId)
    {
        var sedes = await _mediator.Send(new GetAllSedesQuery());
        ViewBag.Sedes = sedes.Data;
        ViewBag.AlojamientoIdPreseleccionado = alojamientoId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateReservaCommand command)
    {
        command.UsuarioId = UsuarioId;

        var user = await _userManager.GetUserAsync(User);
        command.UsuarioEmail  = user?.Email ?? string.Empty;
        command.UsuarioNombre = $"{user?.FirstName} {user?.LastName}".Trim();

        try
        {
            var result = await _mediator.Send(command);
            TempData["Success"] = "Reserva creada correctamente.";
            return RedirectToAction(nameof(Details), new { id = result.Data!.Id });
        }
        catch (AppValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Create));
        }
        catch (NotFoundException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Create));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        await _mediator.Send(new CancelReservaCommand
        {
            ReservaId     = id,
            UsuarioId     = UsuarioId,
            UsuarioEmail  = user?.Email ?? string.Empty,
            UsuarioNombre = $"{user?.FirstName} {user?.LastName}".Trim()
        });

        TempData["Success"] = "Reserva cancelada.";
        return RedirectToAction(nameof(Index));
    }
}
