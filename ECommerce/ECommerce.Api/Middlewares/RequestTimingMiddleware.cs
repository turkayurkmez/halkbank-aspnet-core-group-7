using System;
using System.Diagnostics;


namespace ECommerce.Api.Middlewares;

/*
DİKKAT: Middleware'in LifeTime yapısı Singleton'dur. Yani uygulama ayakta olduğu sürece sadece 1 adet instance'ı vardır. Yani constructor
sadece 1 kez çalışır.

Bu nedenle singleton OLMAYAN bir bağımlılığı (dependency) ASLA constructor'dan enjekte edemezsiniz.
Böyle bir ihtiyaçta tek şanısınız, metot parametresidir!
*/
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;
   // private readonly DemoScopedService _demoScopedService;
    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _logger = logger;
        _next = next;
        //_demoScopedService = demoScopedService;
    }

    public async Task InvokeAsync(HttpContext context, DemoScopedService demoScopedService)
    {
        _logger.LogInformation("2. Kronometre başlatılıyor.");
        var stopWatch = Stopwatch.StartNew();
        await _next(context);
        stopWatch.Stop();

        _logger.LogInformation("4. Response {miliseconds} ms'de oluştu:",
                                stopWatch.ElapsedMilliseconds);

        demoScopedService.SayImWorking();
    }
}
