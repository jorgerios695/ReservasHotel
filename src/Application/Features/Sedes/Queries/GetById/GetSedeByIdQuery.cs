using MediatR;
using PruebaTecnica.Application.Features.Sedes.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Sedes.Queries.GetById;

public class GetSedeByIdQuery : IRequest<Response<SedeDto>>
{
    public int Id { get; set; }
}
