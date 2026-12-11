using System.Diagnostics;
using ECommerce.Api;
using ECommerce.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

//builder nesnesinin amacı, request, response vs gibi bileşenleri konfigüre edip bir httpcontext nesnesi oluşturmak.

builder.Services.AddControllers();
//IoC: Injection Container: Instance'i alınan nesneleri saklayan bir dictionary türü.
builder.Services.AddScoped<DemoScopedService>();
var app = builder.Build();


//kimlik doğrulama
//hata yakalama
//loglama
//Response'a müdahale.

//İstek -> Logging -> Kronometre -> /ping
//Yanıt <-         <-            <-
//Logging middleware
// app.Use(async (context, next) =>
// {
//     app.Logger.LogInformation("1. Http isteği, loglama işlemine geldi.");
//     await next(context);
//     app.Logger.LogInformation("5. Response oluştu: {Method} {Path} -> {StatusCode} döndürdü",
//                             context.Request.Method, context.Request.Path, context.Response.StatusCode);
// });
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<LoggingMiddleware>();
//timing middleware
app.UseMiddleware<RequestTimingMiddleware>();


app.MapGet("/ping", () => Results.Ok(new { message = "Uygulama çalışıyor...Burası 3. nokta " }));

app.MapControllers();


app.Run();

