using System;

namespace ECommerce.Api.Middlewares;

//ASP.NET'in alameti farikalarından biri naming convention'dur. Yani örneğin bu class'ın Middleware kelimesi ile bitmesi, .NET çekirdeğine 
//bunun bir middleware olduğunu söyler.
public class LoggingMiddleware
{

    private readonly RequestDelegate _next;
    public LoggingMiddleware(RequestDelegate next)
    {
         _next = next;
    }

    //...aynı şekilde metodun adının InvokeAsync olması da isteği hangi fonksiyonun yakalayacağını söylemek için yeterli.
    public async Task InvokeAsync(HttpContext context, ILogger<LoggingMiddleware> logger)
    {
        logger.LogInformation("1. Http isteği, loglama işlemine geldi.");
        await _next(context);
        logger.LogInformation("5. Response oluştu: {Method} {Path} -> {StatusCode} döndürdü",
                                context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }

    
}
