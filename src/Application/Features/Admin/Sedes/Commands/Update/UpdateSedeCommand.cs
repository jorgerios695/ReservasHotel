using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Commands.Update;

public class UpdateSedeCommand : IRequest<Response<int>>
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int TipoSede { get; set; }
    public int CapacidadMaxima { get; set; }
}
