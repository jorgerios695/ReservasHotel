using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using PruebaTecnica.Application.Common.Services;

namespace PruebaTecnica.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendPasswordResetAsync(string toEmail, string toName, string resetLink)
    {
        var smtp = _configuration.GetSection("Smtp");
        var host = smtp["Host"]!;
        var port = int.Parse(smtp["Port"]!);
        var user = smtp["User"]!;
        var pass = smtp["Password"]!;
        var from = smtp["From"]!;
        var sender = smtp["SenderName"] ?? "Fondo XYZ";

        Console.WriteLine("──────────────────────────────────────────");
        Console.WriteLine($"[EMAIL] Preparando envío");
        Console.WriteLine($"  Servidor : {host}:{port}");
        Console.WriteLine($"  De       : {sender} <{from}>");
        Console.WriteLine($"  Para     : {toName} <{toEmail}>");
        Console.WriteLine($"  Asunto   : Recuperación de contraseña — Fondo XYZ");
        Console.WriteLine($"  Link     : {resetLink}");
        Console.WriteLine("──────────────────────────────────────────");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(sender, from));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = "Recuperación de contraseña — Fondo XYZ";
        message.Body = new TextPart("html")
        {
            Text = $"""
                <h2>Recuperación de contraseña</h2>
                <p>Hola <strong>{toName}</strong>,</p>
                <p>Hemos recibido una solicitud para restablecer tu contraseña.</p>
                <p>Haz clic en el siguiente enlace para continuar:</p>
                <p><a href="{resetLink}" style="background:#3B82F6;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;">
                   Restablecer contraseña
                </a></p>
                <p>Si no solicitaste este cambio, ignora este correo.</p>
                <hr/>
                <small>Este enlace expira en 1 hora.</small>
                """
        };

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            using var client = new SmtpClient();

            Console.WriteLine($"[EMAIL] Conectando a {host}:{port}...");
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            Console.WriteLine($"[EMAIL] ✅ Conectado");

            Console.WriteLine($"[EMAIL] Autenticando como {user}...");
            await client.AuthenticateAsync(user, pass);
            Console.WriteLine($"[EMAIL] ✅ Autenticado");

            Console.WriteLine($"[EMAIL] Enviando mensaje...");
            var response = await client.SendAsync(message);
            Console.WriteLine($"[EMAIL] ✅ Enviado. Respuesta servidor: {response}");

            await client.DisconnectAsync(true);
            stopwatch.Stop();

            Console.WriteLine($"[EMAIL] ✅ Correo enviado a {toEmail} en {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine("──────────────────────────────────────────");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Console.WriteLine($"[EMAIL] ❌ ERROR enviando a {toEmail} tras {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine($"[EMAIL] ❌ {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine("──────────────────────────────────────────");
            throw;
        }
    }

    public async Task SendReservaConfirmacionAsync(
        string toEmail, string toName,
        int reservaId, string nombreSede, string nombreAlojamiento,
        DateTime fechaInicio, DateTime fechaFin, decimal total)
    {
        var noches = (fechaFin - fechaInicio).Days;
        var body = $"""
            <div style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;">
              <div style="background:#1E40AF;padding:20px;text-align:center;">
                <h1 style="color:#fff;margin:0;font-size:1.4rem;letter-spacing:2px;">FODUN</h1>
                <p style="color:#bfdbfe;margin:4px 0 0;font-size:0.8rem;">Fondo de Docentes Universidad Nacional</p>
              </div>
              <div style="padding:30px;background:#fff;border:1px solid #e0e0e0;">
                <h2 style="color:#8B0000;margin-top:0;">Reserva #@reservaId Recibida</h2>
                <p>Hola <strong>{toName}</strong>, hemos recibido tu reserva correctamente.</p>
                <table style="width:100%;border-collapse:collapse;margin:20px 0;">
                  <tr style="background:#f9f9f9;">
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Sede</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;font-weight:bold;">{nombreSede}</td>
                  </tr>
                  <tr>
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Alojamiento</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;font-weight:bold;">{nombreAlojamiento}</td>
                  </tr>
                  <tr style="background:#f9f9f9;">
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Fecha de llegada</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;">{fechaInicio:dd/MM/yyyy}</td>
                  </tr>
                  <tr>
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Fecha de salida</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;">{fechaFin:dd/MM/yyyy}</td>
                  </tr>
                  <tr style="background:#f9f9f9;">
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Número de noches</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;">{noches}</td>
                  </tr>
                  <tr style="background:#f0e8e8;">
                    <td style="padding:12px 10px;border:1px solid #e0e0e0;color:#1E40AF;font-weight:700;">Total</td>
                    <td style="padding:12px 10px;border:1px solid #e0e0e0;color:#1E40AF;font-weight:900;font-size:1.1rem;">${total:N0}</td>
                  </tr>
                </table>
                <p style="color:#856404;background:#fff3cd;padding:12px;border-radius:4px;font-size:0.88rem;">
                  Tu reserva está <strong>Pendiente de confirmación</strong>. Recibirás una notificación cuando sea confirmada.
                </p>
              </div>
              <div style="padding:15px;text-align:center;color:#999;font-size:0.75rem;border-top:1px solid #e0e0e0;">
                Este correo fue generado automáticamente. Por favor no responda.
              </div>
            </div>
            """.Replace("@reservaId", reservaId.ToString());

        await EnviarAsync(toEmail, toName, $"Reserva #{reservaId} recibida — FODUN", body);
    }

    public async Task SendReservaCancelacionAsync(
        string toEmail, string toName,
        int reservaId, string nombreSede, string nombreAlojamiento,
        DateTime fechaInicio, DateTime fechaFin, decimal total)
    {
        var body = $"""
            <div style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;">
              <div style="background:#1E40AF;padding:20px;text-align:center;">
                <h1 style="color:#fff;margin:0;font-size:1.4rem;letter-spacing:2px;">FODUN</h1>
                <p style="color:#bfdbfe;margin:4px 0 0;font-size:0.8rem;">Fondo de Docentes Universidad Nacional</p>
              </div>
              <div style="padding:30px;background:#fff;border:1px solid #e0e0e0;">
                <h2 style="color:#6c757d;margin-top:0;">Reserva #@reservaId Cancelada</h2>
                <p>Hola <strong>{toName}</strong>, tu reserva ha sido cancelada.</p>
                <table style="width:100%;border-collapse:collapse;margin:20px 0;">
                  <tr style="background:#f9f9f9;">
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Sede</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;font-weight:bold;">{nombreSede}</td>
                  </tr>
                  <tr>
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Alojamiento</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;font-weight:bold;">{nombreAlojamiento}</td>
                  </tr>
                  <tr style="background:#f9f9f9;">
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Fecha de llegada</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;">{fechaInicio:dd/MM/yyyy}</td>
                  </tr>
                  <tr>
                    <td style="padding:10px;border:1px solid #e0e0e0;color:#666;">Fecha de salida</td>
                    <td style="padding:10px;border:1px solid #e0e0e0;">{fechaFin:dd/MM/yyyy}</td>
                  </tr>
                  <tr style="background:#f9e8e8;">
                    <td style="padding:12px 10px;border:1px solid #e0e0e0;color:#1E40AF;font-weight:700;">Total cancelado</td>
                    <td style="padding:12px 10px;border:1px solid #e0e0e0;color:#1E40AF;font-weight:900;font-size:1.1rem;">${total:N0}</td>
                  </tr>
                </table>
                <p style="color:#666;font-size:0.88rem;">
                  Si tienes alguna pregunta, comunícate con nosotros.
                </p>
              </div>
              <div style="padding:15px;text-align:center;color:#999;font-size:0.75rem;border-top:1px solid #e0e0e0;">
                Este correo fue generado automáticamente. Por favor no responda.
              </div>
            </div>
            """.Replace("@reservaId", reservaId.ToString());

        await EnviarAsync(toEmail, toName, $"Reserva #{reservaId} cancelada — FODUN", body);
    }

    private async Task EnviarAsync(string toEmail, string toName, string subject, string htmlBody)
    {
        var smtp   = _configuration.GetSection("Smtp");
        var host   = smtp["Host"]!;
        var port   = int.Parse(smtp["Port"]!);
        var user   = smtp["User"]!;
        var pass   = smtp["Password"]!;
        var from   = smtp["From"]!;
        var sender = smtp["SenderName"] ?? "Fondo XYZ";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(sender, from));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;
        message.Body    = new TextPart("html") { Text = htmlBody };

        var sw = System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine($"[EMAIL] Enviando «{subject}» → {toEmail}");

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(user, pass);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);

        sw.Stop();
        Console.WriteLine($"[EMAIL] ✅ Enviado en {sw.ElapsedMilliseconds}ms");
    }
}
