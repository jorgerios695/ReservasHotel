using System;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Auditorias.Dtos;

public class AuditoriasResultDto
{
    public string TabActiva { get; set; } = "accesos";
    public PaginatedResult<LogAcceso>? Accesos { get; set; }
    public PaginatedResult<LogReservaAdminDto>? LogsReserva { get; set; }

    public bool? FiltroExitoso { get; set; }
    public string? FiltroAccion { get; set; }
    public int PageSize { get; set; } = 20;
}

public class LogReservaAdminDto
{
    public int Id { get; set; }
    public int ReservaId { get; set; }
    public int UsuarioId { get; set; }
    public string UsuarioEmail { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public int? EstadoAnterior { get; set; }
    public int EstadoNuevo { get; set; }
    public decimal TotalCalculado { get; set; }
    public string? Observacion { get; set; }
    public DateTime FechaAccion { get; set; }
}
