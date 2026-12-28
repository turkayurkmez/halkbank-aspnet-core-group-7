using System;
using ECommerce.Application.Exceptions;
using FluentValidation;

namespace ECommerce.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;


    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger,IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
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
            var errors = ex.Errors.GroupBy(e => e.PropertyName)
                                  .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            //log'a yazılabilir

            await Results.ValidationProblem(errors).ExecuteAsync(context);
        }
        catch (EntityNotFoundException ex)
        {
            _logger.LogWarning("{Method} {Path}: {message}", context.Request.Method, context.Request.Path, ex.Message);
            await Results.NotFound(new { message = ex.Message }).ExecuteAsync(context);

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
            await context.Response.WriteAsJsonAsync(new { error = "Beklenmeyen bir hata meydana geldi" });

        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        IResult result = null;
        //isteğin hangi endpoint'e gittiğini loglamak istiyoruz.
        var instance = context.Request.Path.Value;
        var extensions = new Dictionary<string, object>
        {
            ["traceId"] = System.Diagnostics.Activity.Current?.Id ?? context.TraceIdentifier
        };

        switch (ex)
        {
            case ValidationException validation:
                var errors = validation.Errors.GroupBy(e => e.PropertyName)
                                  .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                //log'a yazılabilir
                _logger.LogError("Doğrulama hatası! {details}", string.Join("-", errors.Values.ToArray()));


                result = Results.ValidationProblem(title: "Doğrulama hatası",
                                                   instance: instance,
                                                   errors: errors,
                                                   extensions: extensions,
                                                   statusCode: StatusCodes.Status404NotFound);

                break;
            case EntityNotFoundException:
                _logger.LogWarning("{Method} {Path}: {message}", context.Request.Method, context.Request.Path, ex.Message);
                result = Results.NotFound(new { message = ex.Message });
                break;
            default:
                _logger.LogError(ex, "İşlenmeyen (ve beklenmeyen) bir hata meydana geldi: {Method}, {Path}",
             context.Request.Method, context.Request.Path);
                var detail = _environment.IsDevelopment() ? $"{ex.GetType().Name} : {ex.Message}" : null;
                result = Results.Problem(statusCode: StatusCodes.Status500InternalServerError,
                                         title:"Beklenmeyen hata meydana geldi",
                                         instance:instance,
                                         detail:detail,
                                         extensions:extensions
                                         );

                   
                break;
        }

        await result.ExecuteAsync(context);





    }



}
