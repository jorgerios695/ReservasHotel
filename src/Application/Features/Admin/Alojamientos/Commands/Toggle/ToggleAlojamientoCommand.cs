using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Toggle;

public class ToggleAlojamientoCommand : IRequest<Response<bool>>
{
    public int Id { get; set; }
}
