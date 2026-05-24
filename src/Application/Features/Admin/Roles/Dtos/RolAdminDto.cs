namespace PruebaTecnica.Application.Features.Admin.Roles.Dtos;

public class RolAdminDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int TotalUsuarios { get; set; }
}
