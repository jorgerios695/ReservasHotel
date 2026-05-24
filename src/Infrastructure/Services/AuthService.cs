namespace PruebaTecnica.Infrastructure.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Application.Features.Auth.Dtos;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IAuditService _auditService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<AppRole> roleManager,
        IAuditService auditService,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager         = userManager;
        _signInManager       = signInManager;
        _roleManager         = roleManager;
        _auditService        = auditService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<(bool Success, string Message, AuthResponseDto? Data)> RegisterAsync(RegisterDto request)
    {
        var existingUser = await _userManager.FindByNameAsync(request.UserName);
        if (existingUser != null)
            return (false, "El nombre de usuario ya está en uso", null);

        var user = new AppUser
        {
            UserName  = request.UserName,
            Email     = request.Email,
            FirstName = request.FirstName,
            LastName  = request.LastName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return (false, errors, null);
        }

        var admins   = await _userManager.GetUsersInRoleAsync("Administrador");
        var roleName = admins.Count == 0 ? "Administrador" : "Cliente";
        await _userManager.AddToRoleAsync(user, roleName);

        var roles = await _userManager.GetRolesAsync(user);
        return (true, "Registro exitoso", BuildDto(user, roles));
    }

    public async Task<(bool Success, string Message, AuthResponseDto? Data)> LoginAsync(LoginDto request)
    {
        var ip        = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
        var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();

        var user = await _userManager.FindByNameAsync(request.UserName);

        if (user == null || !user.IsActive)
        {
            await _auditService.LogAccesoAsync(request.UserName, false, ip, userAgent, null, "Usuario no encontrado o inactivo");
            return (false, "Usuario o contraseña inválidos", null);
        }

        var result = await _signInManager.PasswordSignInAsync(user, request.Password,
            isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            await _auditService.LogAccesoAsync(request.UserName, false, ip, userAgent, user.Id, "Contraseña incorrecta");
            return (false, "Usuario o contraseña inválidos", null);
        }

        user.LastLogin = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        await _auditService.LogAccesoAsync(request.UserName, true, ip, userAgent, user.Id);

        var roles = await _userManager.GetRolesAsync(user);
        return (true, "Login exitoso", BuildDto(user, roles));
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    private static AuthResponseDto BuildDto(AppUser user, IList<string> roles) => new()
    {
        UserId    = user.Id,
        UserName  = user.UserName,
        Email     = user.Email,
        FirstName = user.FirstName,
        LastName  = user.LastName,
        Roles     = roles.ToList()
    };
}
