using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Infrastructure.Persistence.Context;

namespace PruebaTecnica.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController : Controller
{
    private readonly ReservasDbContext _db;

    public AdminController(ReservasDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalUsuarios    = await _db.Users.CountAsync();
        ViewBag.TotalSedes       = await _db.Sedes.CountAsync(s => s.IsActive);
        ViewBag.TotalAlojamientos= await _db.Alojamientos.CountAsync(a => a.IsActive);
        ViewBag.TotalTemporadas  = await _db.Temporadas.CountAsync(t => t.IsActive);
        ViewBag.TotalTarifas     = await _db.Tarifas.CountAsync(t => t.IsActive);
        ViewBag.TotalReservas    = await _db.Reservas.CountAsync(r => r.IsActive);
        return View();
    }
}
