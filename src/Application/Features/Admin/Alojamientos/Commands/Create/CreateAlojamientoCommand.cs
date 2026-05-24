using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Create;

public class CreateAlojamientoCommand : IRequest<Response<int>>
{
    public string Nombre { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int TipoAlojamiento { get; set; }
    public int CapacidadMaxima { get; set; }
    public int SedeId { get; set; }
}
