using System;
using FluentValidation;

namespace ECommerce.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            //sonraki pipeline'da olması muhtemel tüm exception'ları yakala:
            await _next(context);
        }
        catch (ValidationException ex)
        {
           var errors = ex.Errors.GroupBy(e=>e.PropertyName)
                                 .ToDictionary(g=>g.Key, g=> g.Select(e=>e.ErrorMessage).ToArray());

           await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İşlenmeyen (ve beklenmeyen) bir hata meydana geldi: {Method}, {Path}",
                context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new {error = "Beklenmeyen bir hata meydana geldi"});

        }
    }



}
