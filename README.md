# Halkbank ASP.NET Core Eğitimi – Grup 7

Bu repo, Halkbank ASP.NET Core eğitimi sırasında geliştirilen örnek **ECommerce** uygulamasını içerir.
Her gün commit'lenen dosyalar incelenerek aşağıdaki günlük bölümlerine işlenir.

## Proje Yapısı

| Yol | Açıklama |
| --- | --- |
| `ECommerce.slnx` | Solution dosyası |
| `ECommerce.Api/` | ASP.NET Core Web API projesi (.NET 10, `Microsoft.AspNetCore.OpenApi`) |

## Çalıştırma

```bash
dotnet run --project ECommerce.Api
```

---

## Günlük Notlar

### 2026-12-10

**Konu: Proje kurulumu ve Middleware Pipeline**

- `ECommerce.Api` Web API projesi ve solution oluşturuldu (.NET 10, OpenAPI paketi eklendi).
- `Program.cs` içinde `WebApplication.CreateBuilder` ile builder yapısı incelendi: builder; request, response gibi bileşenleri konfigüre ederek `HttpContext` oluşturulmasını sağlar.
- `builder.Services.AddControllers()` ile controller desteği eklendi, `app.MapControllers()` ile endpoint'ler eşlendi.
- **Middleware** kavramı anlatıldı (kimlik doğrulama, hata yakalama, loglama, response'a müdahale gibi kullanım alanları).
- `app.Use` ile iki özel middleware yazıldı ve istek/yanıt akışı gözlemlendi:
  - **Logging middleware:** İstek geldiğinde ve response oluştuğunda (metot, path, status code) log yazar.
  - **Timing middleware:** `Stopwatch` ile isteğin işlenme süresini ms cinsinden loglar.
- Pipeline sırası: `İstek → Logging → Kronometre → /ping → Kronometre → Logging → Yanıt` (log adımları 1–5).
- `app.MapGet("/ping", ...)` ile minimal API endpoint'i eklendi (uygulamanın çalıştığını doğrular).

### 2026-12-11

**Konu: Class tabanlı Middleware, DI/IoC, Global Hata Yönetimi ve Options Pattern**

- **Class tabanlı middleware:** Inline `app.Use` yerine `LoggingMiddleware` ve `RequestTimingMiddleware` sınıflarına taşındı, `app.UseMiddleware<T>()` ile eklendi.
  - Convention: sınıf adının `Middleware` ile bitmesi, constructor'da `RequestDelegate next` alması ve `InvokeAsync(HttpContext)` metodu olması yeterlidir.
  - `InvokeAsync` parametrelerine servisler (örn. `ILogger<T>`, `DemoScopedService`) doğrudan enjekte edilebilir.
- **IoC / Dependency Injection:** `builder.Services` instance'ları saklayan bir container'dır. `AddScoped<DemoScopedService>()` ile request başına yaşayan servis kaydedildi.
- **Global hata yönetimi:** `ExceptionHandlingMiddleware` pipeline'ın en başına eklendi.
  - `try/catch` ile sonraki tüm middleware'lerdeki exception'lar yakalanır, loglanır ve `500` + `{ "error": "..." }` JSON'u döner.
  - Response başlamışsa (`HasStarted`) exception yeniden fırlatılır.
  - `ShopController` içindeki `GET /api/shop/hata` endpoint'i hatayı bilerek fırlatarak test eder.
- **Options Pattern (Configuration):**
  - `appsettings.json` içindeki `ShopSettings` section'u (`Currency`, `MaxOrderItems`) `ShopSettingsOption` sınıfına type binding ile bağlanır: `builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection("ShopSettings"))`.
  - Controller'da `IOptions<ShopSettingsOption>` ile okunur; `GET /api/shop/info` ayarları döner.
  - Ortama göre override: `appsettings.Development.json` (EUR), `appsettings.Production.json` (USD), temel dosya (TRY); `launchSettings.json` ile ortam seçilir. Değerlere `app.Configuration["ShopSettings:Currency"]` ile de erişilebilir.
- Güncel pipeline: `ExceptionHandling → Logging → RequestTiming → endpoint`.
