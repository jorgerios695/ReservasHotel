using System;
using System.Threading.Tasks;

namespace PruebaTecnica.Application.Common.Services;

public interface IEmailService
{
    Task SendPasswordResetAsync(string toEmail, string toName, string resetLink);

    Task SendReservaConfirmacionAsync(
        string toEmail, string toName,
        int reservaId, string nombreSede, string nombreAlojamiento,
        DateTime fechaInicio, DateTime fechaFin, decimal total);

    Task SendReservaCancelacionAsync(
        string toEmail, string toName,
        int reservaId, string nombreSede, string nombreAlojamiento,
        DateTime fechaInicio, DateTime fechaFin, decimal total);
}
