using System.Collections.Generic;
using PruebaTecnica.Core.Enums;

namespace PruebaTecnica.Core.Entities;

public class Sede : EntityBase
{
    public string Nombre { get; set; }
    public string Ciudad { get; set; }
    public string Descripcion { get; set; }
    public TipoSede TipoSede { get; set; }
    public int CapacidadMaxima { get; set; }

    public ICollection<Alojamiento> Alojamientos { get; set; } = new List<Alojamiento>();
}
