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
