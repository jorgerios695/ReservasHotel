namespace PruebaTecnica.Infrastructure.Middlewares;

using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using PruebaTecnica.Core.Results;
using System.Text.Json;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Para solicitudes de browser (MVC), re-lanzar para que el handler
            // estándar de ASP.NET Core muestre la página de error correspondiente.
            // Para solicitudes API/Ajax, responder con JSON estructurado.
            var isApiOrAjax =
                context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                context.Request.Headers["Accept"].ToString().Contains("application/json");

            if (!isApiOrAjax)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
                return;
            }

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        int statusCode;
        Dictionary<string, string[]>? errors = null;

        if (exception is PruebaTecnica.Core.Exceptions.AppValidationException validationEx)
        {
            statusCode = 400;
            errors     = validationEx.Errors;
        }
        else if (exception is PruebaTecnica.Core.Exceptions.PruebaTecnicaException appEx)
        {
            statusCode = appEx.StatusCode;
        }
        else
        {
            statusCode = 500;
        }

        context.Response.StatusCode = statusCode;

        var response = new Response
        {
            Success    = false,
            StatusCode = statusCode,
            Message    = exception.Message,
            Errors     = errors,
            Timestamp  = DateTime.UtcNow,
            TraceId    = context.TraceIdentifier
        };

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        => builder.UseMiddleware<ExceptionHandlingMiddleware>();
}
