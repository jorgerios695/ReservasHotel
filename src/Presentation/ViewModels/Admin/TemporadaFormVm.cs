using System;

namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class TemporadaFormVm
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Tipo { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}
