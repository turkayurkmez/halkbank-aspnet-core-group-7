using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

//builder nesnesinin amacı, request, response vs gibi bileşenleri konfigüre edip bir httpcontext nesnesi oluşturmak.

builder.Services.AddControllers();


var app = builder.Build();


//kimlik doğrulama
//hata yakalama
//loglama
//Response'a müdahale.

//İstek -> Logging -> Kronometre -> /ping
//Yanıt <-         <-            <-
//Logging middleware
app.Use(async (context, next) =>
{
    app.Logger.LogInformation("1. Http isteği, loglama işlemine geldi.");
    await next(context);
    app.Logger.LogInformation("5. Response oluştu: {Method} {Path} -> {StatusCode} döndürdü",
                            context.Request.Method, context.Request.Path, context.Response.StatusCode);
});

//timing middleware
app.Use(async (context, next) =>
{
    app.Logger.LogInformation("2. Kronometre başlatılıyor.");
    var stopWatch = Stopwatch.StartNew();
    await next(context);
    stopWatch.Stop();

    app.Logger.LogInformation("4. Response {miliseconds} ms'de oluştu:",
                            stopWatch.ElapsedMilliseconds);
});

app.MapGet("/ping", () => Results.Ok(new { message = "Uygulama çalışıyor...Burası 3. nokta " }));

app.MapControllers();


app.Run();

