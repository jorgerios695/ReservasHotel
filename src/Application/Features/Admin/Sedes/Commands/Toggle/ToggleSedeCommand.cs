using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Commands.Toggle;

public class ToggleSedeCommand : IRequest<Response<bool>>
{
    public int Id { get; set; }
}
