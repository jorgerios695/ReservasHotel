using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Auditorias.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Auditorias.Queries;

public class GetAuditoriasAdminHandler : IRequestHandler<GetAuditoriasAdminQuery, AuditoriasResultDto>
{
    private readonly IGenericRepository<LogAcceso> _logAccesoRepo;
    private readonly IGenericRepository<LogReserva> _logReservaRepo;
    private readonly UserManager<AppUser> _userManager;

    public GetAuditoriasAdminHandler(
        IGenericRepository<LogAcceso> logAccesoRepo,
        IGenericRepository<LogReserva> logReservaRepo,
        UserManager<AppUser> userManager)
    {
        _logAccesoRepo  = logAccesoRepo;
        _logReservaRepo = logReservaRepo;
        _userManager    = userManager;
    }

    public async Task<AuditoriasResultDto> Handle(GetAuditoriasAdminQuery request, CancellationToken cancellationToken)
    {
        var result = new AuditoriasResultDto
        {
            TabActiva     = request.Tab,
            FiltroExitoso = request.Exitoso,
            FiltroAccion  = request.Accion,
            PageSize      = request.PageSize
        };

        if (request.Tab == "reservas")
        {
            var (logs, total) = await _logReservaRepo.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                predicate: !string.IsNullOrEmpty(request.Accion)
                    ? l => l.Accion == request.Accion
                    : null,
                orderBy: q => q.OrderByDescending(l => l.FechaAccion),
                ct: cancellationToken);

            // Load user emails via UserManager
            var usuarioIds = logs.Select(l => l.UsuarioId).Distinct().ToList();
            var usuarios   = new List<AppUser>();
            foreach (var uid in usuarioIds)
            {
                var u = await _userManager.FindByIdAsync(uid.ToString());
                if (u != null) usuarios.Add(u);
            }

            var dtos = logs.Select(l => new LogReservaAdminDto
            {
                Id             = l.Id,
                ReservaId      = l.ReservaId,
                UsuarioId      = l.UsuarioId,
                UsuarioEmail   = usuarios.FirstOrDefault(u => u.Id == l.UsuarioId)?.Email ?? string.Empty,
                Accion         = l.Accion,
                EstadoAnterior = l.EstadoAnterior,
                EstadoNuevo    = l.EstadoNuevo,
                TotalCalculado = l.TotalCalculado,
                Observacion    = l.Observacion,
                FechaAccion    = l.FechaAccion
            }).ToList();

            result.LogsReserva = PaginatedResult<LogReservaAdminDto>.Create(dtos, total, request.PageNumber, request.PageSize);
        }
        else
        {
            var (logs, total) = await _logAccesoRepo.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                predicate: request.Exitoso.HasValue
                    ? l => l.Exitoso == request.Exitoso.Value
                    : null,
                orderBy: q => q.OrderByDescending(l => l.FechaHora),
                ct: cancellationToken);

            result.Accesos = PaginatedResult<LogAcceso>.Create(logs.ToList(), total, request.PageNumber, request.PageSize);
        }

        return result;
    }
}
