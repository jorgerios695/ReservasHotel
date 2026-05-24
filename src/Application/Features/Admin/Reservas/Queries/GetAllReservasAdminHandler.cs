using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Reservas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Reservas.Queries;

public class GetAllReservasAdminHandler
    : IRequestHandler<GetAllReservasAdminQuery, PaginatedResult<ReservaAdminDto>>
{
    private readonly IGenericRepository<Reserva> _reservaRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;
    private readonly UserManager<AppUser> _userManager;

    public GetAllReservasAdminHandler(
        IGenericRepository<Reserva> reservaRepo,
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Sede> sedeRepo,
        UserManager<AppUser> userManager)
    {
        _reservaRepo     = reservaRepo;
        _alojamientoRepo = alojamientoRepo;
        _sedeRepo        = sedeRepo;
        _userManager     = userManager;
    }

    public async Task<PaginatedResult<ReservaAdminDto>> Handle(
        GetAllReservasAdminQuery request, CancellationToken cancellationToken)
    {
        var (reservas, total) = await _reservaRepo.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            predicate: r => r.IsActive
                && (!request.Estado.HasValue || r.Estado == (EstadoReserva)request.Estado.Value),
            orderBy: q => q.OrderByDescending(r => r.CreatedAt),
            ct: cancellationToken);

        if (!reservas.Any())
            return PaginatedResult<ReservaAdminDto>.Empty();

        var alojamientoIds = reservas.Select(r => r.AlojamientoId).Distinct();
        var alojamientos   = await _alojamientoRepo.GetAllAsync(a => alojamientoIds.Contains(a.Id), ct: cancellationToken);

        // Filter by SedeId in-memory if requested
        IReadOnlyList<Reserva> reservasFiltradas = reservas;
        if (request.SedeId.HasValue)
        {
            var alojamientoIdsFiltrados = alojamientos
                .Where(a => a.SedeId == request.SedeId.Value)
                .Select(a => a.Id)
                .ToHashSet();

            reservasFiltradas = reservas
                .Where(r => alojamientoIdsFiltrados.Contains(r.AlojamientoId))
                .ToList();
        }

        var sedeIds = alojamientos.Select(a => a.SedeId).Distinct();
        var sedes   = await _sedeRepo.GetAllAsync(s => sedeIds.Contains(s.Id), ct: cancellationToken);

        // Load users by id using UserManager
        var usuarioIds = reservasFiltradas.Select(r => r.UsuarioId).Distinct().ToList();
        var usuarios   = new List<AppUser>();
        foreach (var uid in usuarioIds)
        {
            var u = await _userManager.FindByIdAsync(uid.ToString());
            if (u != null) usuarios.Add(u);
        }

        var dtos = reservasFiltradas.Select(r =>
        {
            var alojamiento = alojamientos.FirstOrDefault(a => a.Id == r.AlojamientoId);
            var sede        = sedes.FirstOrDefault(s => s.Id == alojamiento?.SedeId);
            var usuario     = usuarios.FirstOrDefault(u => u.Id == r.UsuarioId);

            return new ReservaAdminDto
            {
                Id                = r.Id,
                NombreUsuario     = $"{usuario?.FirstName} {usuario?.LastName}".Trim(),
                EmailUsuario      = usuario?.Email ?? string.Empty,
                NombreSede        = sede?.Nombre ?? string.Empty,
                NombreAlojamiento = alojamiento?.Nombre ?? string.Empty,
                FechaInicio       = r.FechaInicio,
                FechaFin          = r.FechaFin,
                NumeroPersonas    = r.NumeroPersonas,
                Total             = r.TotalCalculado,
                Estado            = (int)r.Estado,
                EstadoNombre      = r.Estado.ToString(),
                CreatedAt         = r.CreatedAt
            };
        }).ToList();

        return PaginatedResult<ReservaAdminDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
