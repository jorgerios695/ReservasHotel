using System;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Admin.Reservas.Queries;
using PruebaTecnica.Application.Features.Admin.Sedes.Queries;
using PruebaTecnica.Application.Features.Reservas.Commands.Confirm;
using PruebaTecnica.Presentation.ViewModels.Admin;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminReservasController : Controller
{
    private readonly IMediator _mediator;

    public AdminReservasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(int? estado, int? sedeId, int pageNumber = 1, int pageSize = 10)
    {
        var paginado = await _mediator.Send(new GetAllReservasAdminQuery
        {
            Estado     = estado,
            SedeId     = sedeId,
            PageNumber = pageNumber,
            PageSize   = pageSize
        });

        var sedes = await _mediator.Send(new GetAllSedesAdminQuery());

        return View(new ReservasAdminIndexVm
        {
            Paginado = paginado,
            Sedes    = sedes.Where(s => s.IsActive).OrderBy(s => s.Nombre).ToList(),
            Estado   = estado,
            SedeId   = sedeId,
            PageSize = pageSize
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(int id)
    {
        try
        {
            await _mediator.Send(new ConfirmarReservaCommand { ReservaId = id });
            TempData["Success"] = "Reserva confirmada correctamente.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
