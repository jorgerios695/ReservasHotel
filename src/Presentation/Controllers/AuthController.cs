namespace PruebaTecnica.Presentation.Controllers;

using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Application.Features.Auth.Commands.ForgotPassword;
using PruebaTecnica.Application.Features.Auth.Commands.Login;
using PruebaTecnica.Application.Features.Auth.Commands.Register;
using PruebaTecnica.Application.Features.Auth.Commands.ResetPassword;
using PruebaTecnica.Core.Exceptions;

[Controller]
public class AuthController : Controller
{
    private readonly IMediator _mediator;
    private readonly IAuthService _authService;

    public AuthController(IMediator mediator, IAuthService authService)
    {
        _mediator    = mediator;
        _authService = authService;
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterCommand command, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        try
        {
            await _mediator.Send(command);
            TempData["Success"] = "Cuenta creada exitosamente. ¡Bienvenido!";
            return RedirectToLocal(returnUrl) ?? RedirectToAction("Index", "Home");
        }
        catch (AppValidationException ex) { AddValidationErrors(ex); return View(command); }
        catch (ConflictException ex)     { ModelState.AddModelError(string.Empty, ex.Message); return View(command); }
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginCommand command, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        try
        {
            await _mediator.Send(command);
            return RedirectToLocal(returnUrl) ?? RedirectToAction("Index", "Home");
        }
        catch (AppValidationException ex)  { AddValidationErrors(ex); return View(command); }
        catch (UnauthorizedException ex)   { ModelState.AddModelError(string.Empty, ex.Message); return View(command); }
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult ForgotPassword() => View();

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordCommand command)
    {
        if (!ModelState.IsValid) return View(command);

        command.BaseUrl = $"{Request.Scheme}://{Request.Host}";
        await _mediator.Send(command);
        TempData["Success"] = "Si el correo está registrado, recibirás las instrucciones en tu bandeja de entrada.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet, AllowAnonymous]
    public IActionResult ResetPassword(string email, string token)
    {
        return View(new ResetPasswordCommand { Email = email, Token = token });
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordCommand command)
    {
        try
        {
            await _mediator.Send(command);
            TempData["Success"] = "Contraseña actualizada. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }
        catch (AppValidationException ex) { AddValidationErrors(ex); return View(command); }
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private void AddValidationErrors(AppValidationException ex)
    {
        foreach (var (field, messages) in ex.Errors)
            foreach (var msg in messages)
                ModelState.AddModelError(field, msg);
    }

    private IActionResult? RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return null;
    }
}
