using MediatR;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;

public class GetAlojamientoByIdAdminQuery : IRequest<AlojamientoAdminDto>
{
    public int Id { get; set; }
}
