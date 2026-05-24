using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Features.Admin.Usuarios.Commands.SetRole;
using PruebaTecnica.Application.Features.Admin.Usuarios.Commands.ToggleUsuario;
using PruebaTecnica.Application.Features.Admin.Usuarios.Queries;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminUsuariosController : Controller
{
    private readonly IMediator _mediator;
    private readonly UserManager<AppUser> _userManager;

    public AdminUsuariosController(IMediator mediator, UserManager<AppUser> userManager)
    {
        _mediator    = mediator;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
        => View(await _mediator.Send(new GetAllUsuariosAdminQuery()));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var currentId = int.Parse(_userManager.GetUserId(User)!);
        try
        {
            var result = await _mediator.Send(new ToggleUsuarioCommand
            {
                UsuarioId     = id,
                CurrentUserId = currentId
            });
            TempData["Success"] = result.Message;
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(int id, string role)
    {
        var currentId = int.Parse(_userManager.GetUserId(User)!);
        try
        {
            var result = await _mediator.Send(new SetRoleCommand
            {
                UsuarioId     = id,
                Role          = role,
                CurrentUserId = currentId
            });
            TempData["Success"] = result.Message;
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
