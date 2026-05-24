using System;
using System.Collections.Generic;
using PruebaTecnica.Core.Enums;

namespace PruebaTecnica.Core.Entities;

public class Temporada : EntityBase
{
    public string Nombre { get; set; }
    public TipoTemporada Tipo { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();
}
