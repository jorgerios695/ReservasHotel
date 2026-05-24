using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Admin.Roles.Queries;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminRolesController : Controller
{
    private readonly IMediator _mediator;

    public AdminRolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
        => View(await _mediator.Send(new GetAllRolesAdminQuery()));
}
