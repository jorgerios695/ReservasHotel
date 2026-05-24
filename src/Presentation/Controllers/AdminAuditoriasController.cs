using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Admin.Auditorias.Queries;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminAuditoriasController : Controller
{
    private readonly IMediator _mediator;

    public AdminAuditoriasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(
        string tab = "accesos",
        int pageNumber = 1, int pageSize = 20,
        bool? exitoso = null, string? accion = null)
    {
        var result = await _mediator.Send(new GetAuditoriasAdminQuery
        {
            Tab        = tab,
            PageNumber = pageNumber,
            PageSize   = pageSize,
            Exitoso    = exitoso,
            Accion     = accion
        });

        return View(result);
    }
}
