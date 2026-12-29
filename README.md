# Halkbank ASP.NET Core Eğitimi – Grup 7

Bu repo, Halkbank ASP.NET Core eğitimi sırasında geliştirilen örnek **ECommerce** uygulamasını içerir.
Her gün commit'lenen dosyalar incelenerek aşağıdaki günlük bölümlerine işlenir.

## Proje Yapısı

| Yol | Açıklama |
| --- | --- |
| `ECommerce/ECommerce.slnx` | Solution dosyası |
| `ECommerce/ECommerce.Api/` | ASP.NET Core Web API projesi (.NET 10, `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore`, `Serilog.AspNetCore`, `Serilog.Sinks.Seq`) – controller'lar, middleware'ler, options, yetkilendirme (`Authorization/`), OpenAPI dönüştürücüleri (`OpenApi/`) |
| `ECommerce/ECommerce.Application/` | Uygulama katmanı – özellik dilimleri (`Features/Products/Commands`, `Features/Products/Queries`, `Features/Auth`), kimlik doğrulama yardımcıları (`Auth/`), MediatR pipeline davranışları (`Behaviors/`), servisler (`IProductService`, `ProductService`, `NotificationService`), istek modelleri (`Requests/`), yanıt modelleri (`Responses/`), Mapster yapılandırmaları (`Mappings/`), FluentValidation doğrulayıcıları (`Validators/`), bildirim kanalları (`Notifications/`), özel exception'lar (`Exceptions/`) |
| `ECommerce/ECommerce.Domain/` | Domain katmanı – entity'ler (`Product`, `Category`, `Customer`, `Order`, `OrderItem`, işaretleyici arayüz `IEntity`), repository sözleşmeleri (`Contracts/`: `IRepository<T>`, `IProductRepository`, `IUnitOfWork`) |
| `ECommerce/ECommerce.Infrastructure/` | Altyapı katmanı – EF Core + SQLite (`Data/AppDbContext.cs`, `Data/DbSeeder.cs`, `Migrations/`), repository uygulamaları (`Repositories/Repository.cs` generic taban, `ProductRepository.cs`, `OrderRepository.cs`, `UnitOfWork.cs`) |
| `ECommerce/ECommerce.Tests/` | Test projesi (xUnit, Moq, FluentAssertions) – unit testler (`Domain/`, `Application/`) ve integration testleri (`IntegrationTests/`) |
| `.devcontainer/` | Dev Container tanımı: .NET 10 SDK (`app`) ve log sunucusu Seq (`seq`) – `docker-compose.yml` |
| `dotnet-tools.json` | Repoya özel .NET araçları (`dotnet-ef`) |
| `Demo.Solid/SolidDemo/` | SOLID prensiplerini anlatan konsol demosu (`SRP.cs`, `OCP.cs`, `LSP.cs`, `ISP.cs`) |
| `Demo.LifeTime.MVC/` | DI yaşam sürelerini (Singleton / Scoped / Transient) gösteren ASP.NET Core MVC demosu |

Katman bağımlılıkları: `Api → Application → Domain` ve `Api → Infrastructure → Domain`. Repository arayüzleri `Domain`'de olduğundan `Application` (servisler) ve `Infrastructure` (uygulamalar) birbirini tanımadan aynı sözleşmeye bağlanır.

## Çalıştırma

Projeyi VS Code'da **Dev Containers: Reopen in Container** ile açınca .NET SDK ve Seq birlikte ayağa kalkar. Seq arayüzü host'ta `http://localhost:5342` adresindedir (parolasız; yalnızca yerel eğitim kullanımı için). Aşağıdaki komutlar container içinde çalıştırılır.

```bash
dotnet run --project ECommerce/ECommerce.Api
dotnet run --project Demo.Solid/SolidDemo
dotnet test ECommerce/ECommerce.Tests
```

Veritabanı (EF Core) komutları, repo kök dizininde:

```bash
dotnet tool restore
dotnet ef database update --project ECommerce/ECommerce.Infrastructure --startup-project ECommerce/ECommerce.Api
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

### 2026-12-14

**Konu: SOLID – Single Responsibility (SRP) ve Open/Closed (OCP) Prensipleri, Katmanlı Yapı**

SOLID prensipleri, gelecekte olası değişikliklerin minimum çabayla ve sistemi en az etkileyecek biçimde yapılmasını sağlar.

- **Proje yapısı:** `ECommerce.Api` ve `ECommerce.slnx`, `ECommerce/` klasörü altına taşındı; `Demo.Solid/SolidDemo` konsol projesi eklendi. Solution'a `ECommerce.Application` ve `ECommerce.Domain` projeleri eklendi (`Api → Application → Domain`).
- **SRP – Single Responsibility Principle** (`SRP.cs`): Bir sınıfın değişmesi için tek bir sebep olmalı.
  - *Önce:* `CreateProductScreenBefore` ekran işi yanında DB bağlantısı, SMTP/e-posta gönderimi de yapıyordu (birden çok değişim sebebi).
  - *Sonra:* DB işi `DbHelper`, e-posta işi `EmailSender` sınıfına taşındı; `CreateProductScreenAfter` yalnızca kullanıcı girdisini alıp sonucu göstermekten sorumlu.
  - Projeye uygulaması: `ProductsController` yalnızca HTTP isteğini yakalayıp response döndürür; ürün verisi `ECommerce.Application/Services/ProductService`, model `ECommerce.Domain/Entities/Product` (Id, Name, Sku, Price, Stock, CategoryId) içinde. (Not: controller'da `new ProductService()` hâlâ doğrudan oluşturuluyor; DI ile enjekte edilmesi sonraki adım.)
  - `GET /api/products` örnek ürün listesini döner; `POST` henüz boş iskelet.
- **OCP – Open/Closed Principle** (`OCP.cs`): Sınıflar gelişime açık, değişime kapalı olmalı.
  - *Önce:* `OrderManagerBefore.GetDiscountedPrice`, `CardType` enum'u üzerinde `switch` ile indirim hesaplar; yeni kart tipi için metot değiştirilmek zorundadır.
  - *Sonra:* `CardTypeAfter` soyut sınıfı ve `Standard` (%5), `Silver` (%10), `Gold` (%15), `Premium` (%20) türevleri; `OrderManagerAfter` hesaplamayı polimorfik olarak `Card.GetDiscountedPrice(price)` ile delege eder. Yeni kart tipi, mevcut kod değişmeden yeni bir sınıf eklenerek sağlanır (`Program.cs` içinde `Premium` ile gösterildi).

### 2026-12-15

**Konu: LSP, ISP, DIP, Notification sistemi ve DI yaşam süreleri**

- **Demo.Solid – LSP** (`LSP.cs`): `Square : Rectangle` mirası, `Width`/`Height` setter'larını ezerek taban sınıfın davranışını bozduğu için kaldırıldı (kod yorum satırı olarak bırakıldı). Çözüm: ortak `IArea` arayüzü; `Rectangle` ve `Square` bu arayüzü bağımsız uygular, `Geometry.GetShape` `IArea` döndürür.
- **Demo.Solid – ISP** (`ISP.cs`): `IMath` (`Sum`, `Multiply`) ve `IComplexMath` (`Pow`, `SqrRoot`) ayrıldı; `SimpleMath` yalnızca kullanabildiği arayüzü uygular.
- **Demo.LifeTime.MVC:** `Singleton`, `Scoped`, `Transient` yaşam sürelerini aynı sayfada kıyaslayan MVC projesi. `HomeController` ve `GuidService` bağımlılıklarını arayüzler (`ISingleton`, `IScoped`, `ITransient`) üzerinden constructor ile alır. Solution'a eklendi.
- **ECommerce – Notification sistemi:** `INotificationChannel` arayüzü ve `EmailChannel`, `SMSChannel`, `WhatsAppChannel` uygulamaları; `NotificationService` kayıtlı tüm kanalları `IEnumerable<INotificationChannel>` ile alıp sırayla çağırır. `POST /api/products` ürün eklenince bildirim gönderir.
- **ECommerce – DI:** `ProductsController` artık `ProductService` ve `NotificationService`'i constructor'dan alır; `Program.cs`'te `AddScoped<ProductService>()` ve kanallar için `AddSingleton<INotificationChannel, ...>()` kayıtları var.
- **ECommerce – Repository sözleşmeleri:** `IRepository<T>` (genel CRUD) ve `IProductRepository : IRepository<Product>` (kategoriye göre listeleme, arama) tanımlandı; henüz uygulaması yok.

#### ECommerce içinde SOLID'e uygun olan kısımlar

| Prensip | Nerede | Neden uygun |
| --- | --- | --- |
| **SRP** | `ProductsController`, `ProductService`, `Product` | Controller yalnızca HTTP isteği/yanıtı, servis ürün verisi, entity model sorumluluğunu taşır. |
| **SRP** | `EmailChannel`, `SMSChannel`, `WhatsAppChannel`, `NotificationService` | Her kanal yalnızca kendi gönderim yolundan; servis yalnızca kanalları yönetmekten sorumlu. |
| **OCP** | `NotificationService` + `INotificationChannel` | Yeni kanal (ör. Telegram) için yeni sınıf yazıp `Program.cs`'e kaydetmek yeterli; `NotificationService` ve controller değişmez. |
| **LSP** | `INotificationChannel` uygulamaları | Üç kanal da `Name` ve `SendAsync` sözleşmesine uyar; `NotificationService` hangisi olduğunu bilmeden hepsini aynı biçimde kullanır. |
| **ISP** | `IRepository<T>` / `IProductRepository` | Genel CRUD ile ürüne özgü sorgular ayrı arayüzlerde; `INotificationChannel` de küçük ve tek amaçlı. |
| **DIP** | `NotificationService`, DI kayıtları | `NotificationService` somut kanallara değil `INotificationChannel` soyutlamasına bağlı; somut sınıflar `Program.cs`'te (composition root) bağlanır. |

#### Henüz tam uymayan / sonraki adımlar

- **DIP (kısmi):** `ProductsController` somut `ProductService` ve `NotificationService` sınıflarına bağlı; `IProductService` / `INotificationService` arayüzleri eklenmeli. `ProductService` de henüz `IProductRepository` kullanmıyor (veri sınıf içinde sabit liste).
- **Repository:** `IRepository<T>.GetById()` parametresiz, `ListProductsAsync` adı genel `T` için ürüne özgü; `Create` endpoint'i ürünü henüz kaydetmiyor, yalnızca bildirim gönderiyor.
- **ISP / LSP:** `IRepository<T>` içindeki `Update`/`Delete` salt-okunur senaryolarda zorunlu olur; gerekirse okuma/yazma ayrılabilir.

### 2026-12-16

**Konu: Domain modelleme, Entity ilişkileri ve Entity Framework Core (Code First, SQLite)**

- **Domain entity'leri:** `Product`'ın yanına `Category`, `Customer`, `Order`, `OrderItem` eklendi.
  - İlişkiler: `Category` 1–N `Product`, `Customer` 1–N `Order`, `Order` 1–N `OrderItem`, `Product` 1–N `OrderItem`.
  - `OrderItem.Price` satın alma anındaki fiyatı tutar; ürünün fiyatı sonradan değişse de sipariş etkilenmez.
  - `Order.CalculateTotal()` ile toplam tutar entity'nin kendi davranışı olarak hesaplanır.
- **Navigation property analizi:** Her ilişki için iki yönlü property gerekmez. `Product.OrderItems`, `OrderItem.Product` ve `OrderItem.Order` gereksiz bulunup yorum satırında bırakıldı.
- **Data Annotations:** `Product.Name` ve `Price` üzerine `[Required]` ve Türkçe hata mesajları eklendi.
- **Infrastructure katmanı:** `ECommerce.Infrastructure` projesi oluşturuldu (`Microsoft.EntityFrameworkCore.Sqlite`), solution'a eklendi ve `Api`'den referans verildi.
- **DbContext** (`AppDbContext`): Her entity için `DbSet<T>`; ayarlar constructor'daki `DbContextOptions` ile dışarıdan alınır.
  - Bağlantı cümlesi kritik veri içerebileceği için koda (`OnConfiguring`) yazılmaz; `appsettings.json` içindeki `ConnectionStrings:Default` değerinden okunur.
  - `Program.cs`: `AddDbContext<AppDbContext>(option => option.UseSqlite(connectionString))`.
- **Fluent API** (`OnModelCreating`):
  - `Category.Name` zorunlu, en fazla 200 karakter.
  - `Product.Sku` zorunlu, en fazla 50 karakter, **unique index**.
  - `Product.Price` için `decimal(10,2)` kolon tipi.
  - Navigation property olmadan da ilişki kurulabilir: `HasOne<Product>().WithMany()` / `HasMany(...).WithOne()` ve `HasForeignKey`.
  - Silme davranışı: `Order` silinince `OrderItem`'lar da silinir (`Cascade`); `OrderItem → Product` ilişkisinde `NoAction`.
- **Migration:** `dotnet-ef` local tool olarak (`dotnet-tools.json`), `Microsoft.EntityFrameworkCore.Design` paketi `Api` projesine eklendi. `init` migration'ı ile SQLite veritabanı (`ecommerce.db`) oluşturuldu.

  ```bash
  dotnet ef migrations add init --project ECommerce/ECommerce.Infrastructure --startup-project ECommerce/ECommerce.Api
  ```

- **İstek örneği:** `ECommerce.Api.http` içindeki `POST /api/products` isteğine JSON gövdesi eklendi.

#### Dikkat edilecek noktalar / sonraki adımlar

- `decimal` bir value type olduğundan `Price` üzerindeki `[Required]` etkisizdir; gönderilmezse `0` kabul edilir. Gerekirse `[Range]` kullanılabilir.
- `AppDbContext` henüz servislerde kullanılmıyor: `ProductService` hâlâ sabit listeden okuyor, `POST /api/products` ürünü kaydetmiyor.

### 2026-12-17

**Konu: Repository Pattern, servis katmanında DIP, veritabanı seed'i ve OpenAPI/Scalar dokümantasyonu**

- **DIP – servis arayüzü:** `ProductsController` artık somut `ProductService`'e değil `IProductService` arayüzüne bağlı; `Program.cs`'te `AddScoped<IProductService, ProductService>()`. Somut sınıfa bağımlılık "tightly coupled" (sıkı bağ) olur; arayüz sayesinde controller, servisin yerine geçecek başka bir uygulamadan etkilenmez.
- **Repository sözleşmelerinin taşınması:** `IRepository<T>` ve `IProductRepository`, `Application/Contracts` yerine `ECommerce.Domain/Contracts` altına alındı (namespace `ECommerce.Domain.Contracts`). Böylece `Application` ve `Infrastructure` katmanları sözleşmeyi `Domain`'den alır.
- **`ProductService` + `IProductRepository`:** Sabit liste kaldırıldı; servis, constructor'dan `IProductRepository` alıp veriyi repository üzerinden okur/yazar. Eski 12-15 notundaki "servis repository kullanmıyor" maddesi böylece kapandı.
  - `IProductService`: `GetProductsAsync()`, `GetProductAsync(int id)`, `CreateAsync(Product)`.
  - `IRepository<T>.GetById()` artık `GetById(int id)` (12-15'teki parametresiz imza hatası düzeltildi).
- **`ProductRepository` (EF Core):** `AppDbContext`'i constructor'dan alır ve `IProductRepository`'yi uygular; `Program.cs`'te `AddScoped<IProductRepository, ProductRepository>()`.
  - Çalışan metotlar: `AddAsync` (ekler ve `SaveChangesAsync` çağırır), `GetById`, `ListProductsAsync`.
  - `Update`, `Delete`, `GetProductsByCategoryAsync`, `Search` henüz `NotImplementedException` fırlatır.
- **`AsNoTracking()`:** Salt-okunur sorgularda (`GetById`, `ListProductsAsync`) EF Core'un change tracking'i kapatıldı; nesneler izlenmediği için bellek ve CPU maliyeti düşer. Güncelleme yapılacak sorgularda kullanılmamalıdır.
- **Controller endpoint'leri:**
  - `GET /api/products/{id}` eklendi (id'ye göre ürün).
  - `POST /api/products` artık ürünü gerçekten kaydeder ve `201 Created` + `Location` başlığı döner (`CreatedAtAction(nameof(Get), new { id }, product)`); ardından satıcıya bildirim gönderilir.
  - `ECommerce.Api.http` dosyasına örnek `POST` (fiyat dahil) ve `GET /api/products/4` istekleri eklendi.
- **`DbSeeder`** (`Infrastructure/Data/DbSeeder.cs`): Development ortamında uygulama başlarken `Database.MigrateAsync()` ile bekleyen migration'ları uygular; kategori yoksa 3 kategori (Oyuncak, Bilgisayar, Kitap), her birine bir ürün ve 3 örnek müşteri ekler.
- **OpenAPI + Scalar:** `Scalar.AspNetCore` paketi eklendi; `AddOpenApi()` ile doküman üretilir, Development ortamında `app.MapOpenApi()` ve `app.MapScalarApiReference()` ile etkinleşir. Scalar arayüzü varsayılan olarak `/scalar` adresinde açılır, OpenAPI JSON'u `/openapi/v1.json` adresindedir.

#### Dikkat edilecek noktalar / sonraki adımlar

- **Seed hatası:** `DbSeeder`'da müşteri ekleme `if (!await db.Categories.AnyAsync())` bloğunun **dışında**; uygulama her Development başlangıcında aynı 3 müşteriyi tekrar ekler. Müşteri ekleme bloğun içine alınmalı (ya da `Customers.AnyAsync()` ile ayrıca kontrol edilmeli).
- **404 yok:** `GET /api/products/{id}` bulunamayan ürün için `200 OK` + boş gövde döner; `NotFound()` dönmesi gerekir. `IProductService.GetProductAsync` dönüş tipi de `Product?` olmalı (arayüzde `Product`, uygulamada `Product?`).
- **Doğrulama:** `POST` içinde model doğrulaması ve `Category` varlığı kontrol edilmiyor; geçersiz `CategoryId` veritabanı hatasına (500) yol açar. `Product` doğrudan API modeli olarak kullanılıyor; ileride DTO'ya geçilebilir.
- **Bildirim sırası:** Ürün kaydedildikten sonra bildirim gönderilir; bildirim hata verirse ürün yine de kaydedilmiş olur.
- **Tamamlanmamış repository:** `Update`, `Delete`, `Search`, `GetProductsByCategoryAsync` uygulanmadı; `Update`/`Delete` ayrıca `async` değil, `SaveChanges` çağrısı kimin sorumluluğunda olmalı (Unit of Work) kararlaştırılmadı.
- **DIP (kısmi):** `NotificationService` hâlâ somut sınıf olarak enjekte ediliyor; `INotificationService` arayüzü eklenebilir.
- **Veritabanı dosyası:** `ecommerce.db` repoda takipli olduğundan her çalıştırmada değişiklik olarak görünür; `.gitignore`'a eklenmesi düşünülebilir.

### 2026-12-18

**Konu: Eager Loading (`Include`), generic Repository tabanı, `IEntity` kısıtı ve predicate ile filtreleme**

- **Eager Loading – `Include`:** `ProductRepository.GetProductsByCategoryAsync` artık çalışıyor: `AsNoTracking().Include(p => p.Category).Where(p => p.CategoryId == categoryId)`.
  - `Include`, join ile hangi navigation property'nin yükleneceğini geliştiricinin açıkça belirlemesidir (Eager Loading).
  - Alternatif **Lazy Loading**, navigation property'leri otomatik yükler; döngü içinde tetiklenince **N + 1 problemi** (her kayıt için ayrı sorgu) doğurur, bu yüzden tercih edilmez.
  - `OrderRepository.GetOrderDetail` ile çok seviyeli yükleme gösterildi: `Include(Customer)` + `Include(OrderItems).ThenInclude(Product).ThenInclude(Category)`. Bu metot hiçbir yerden çağrılmaz, yalnızca örnektir.
  - Bunun için `OrderItem.Product` navigation property'si yorumdan çıkarıldı (12-16'daki "gereksiz" kararı, `ThenInclude` ihtiyacıyla değişti).
- **Yeni endpoint:** `GET /api/products/getByCategory/{categoryId}` → `IProductService.GetProductsWihCategoryAsync` → `IProductRepository.GetProductsByCategoryAsync`.
- **Döngüsel referans:** `Category ↔ Product` ilişkisi JSON serileştirmede döngü yarattığı için `AddControllers().AddJsonOptions(... ReferenceHandler = ReferenceHandler.IgnoreCycles)` eklendi.
- **`IEntity` işaretleyici arayüzü:** Üyesi olmayan, yalnızca sınıfları işaretleyen arayüz; `Product`, `Category`, `Customer`, `Order`, `OrderItem` uygular. `IRepository<T>` kısıtı `where T : class, IEntity, new()` oldu; böylece repository'ye yalnızca domain entity'leri verilebilir.
- **Generic `Repository<T>` (Infrastructure):** `AppDbContext` alan tek bir taban sınıf; `AddAsync`, `GetById` (`FindAsync`), `ListProductsAsync`, `Update`, `Delete` metotlarını bir kez yazar. `protected Db` ve `Set` (`Db.Set<T>()`) türetilmiş sınıflara açılır.
  - `ProductRepository`, `Repository<Product>`'tan türetildi (`: Repository<Product>(db), IProductRepository`); tekrarlanan CRUD kodu silindi, yalnızca ürüne özgü `GetProductsByCategoryAsync` ve `Search` kaldı. (DRY; 12-17'deki `NotImplementedException` metotları `Update`, `Delete` ve `Search` artık çalışır durumda.)
- **Predicate ile filtreleme:** `ListProductsAsync(Expression<Func<T, bool>> predicate = null)` – koşul verilirse `Where` ile veritabanı sorgusuna eklenir; `Search(name)` bu sayede `ListProductsAsync(p => p.Name.Contains(...))` olarak yazıldı. `Expression` kullanımı, filtrenin bellekte değil SQL tarafında çalışmasını sağlar.
- **Küçük düzeltmeler:**
  - `ExceptionHandlingMiddleware`: `LogError` artık exception nesnesini (`ex`) de alır; stack trace loga düşer.
  - `DbSeeder`: Müşteri ekleme `Categories.AnyAsync()` bloğunun içine alındı; 12-17'de not edilen "her başlangıçta müşterilerin tekrar eklenmesi" hatası kapandı.

#### Dikkat edilecek noktalar / sonraki adımlar

- **`Search` çevrilemeyebilir:** `p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)` EF Core'da SQL'e çevrilemez ve çalışma anında hata verebilir; `EF.Functions.Like(p.Name, $"%{name}%")` ya da `Name.ToLower().Contains(name.ToLower())` kullanılmalı. Ayrıca henüz controller'da bu metoda ulaşan bir endpoint yok.
- **`GetById` davranışı değişti:** Önceki `AsNoTracking().FirstOrDefaultAsync` yerine `FindAsync` kullanılıyor; nesne artık **izleniyor** (12-17'deki `AsNoTracking` kazancı bu metot için kayboldu). `FindAsync(id)` ayrıca anahtarın `Id` olduğunu varsayar, ama `IEntity` içinde `Id` tanımlı değil; `int Id { get; }` eklenirse kısıt daha anlamlı olur.
- **`SaveChanges` her işlemde:** `Update` ve `Delete` senkron `SaveChanges()` çağırıyor, `AddAsync` ise `SaveChangesAsync()`; birden çok işlemi tek transaction'da toplamak için **Unit of Work** kararı hâlâ verilmedi.
- **Varsayılan parametre:** `Expression<...> predicate = null` nullable uyarısı üretir; `= null` yerine `Expression<...>? predicate = null` yazılmalı.
- **İsimlendirme:** `GetProductsWihCategoryAsync` (yazım hatası: `Wih`) ve `ListProductsAsync` genel `T` için ürüne özgü bir ad; `ListAsync` gibi nötr bir isim daha uygun.
- **`Repository<T>` DI kaydı yok:** `Program.cs`'te yalnızca `IProductRepository` kayıtlı; `OrderRepository` arayüzsüz ve kayıtsız.
- **Önceki notlar hâlâ geçerli:** `GET /api/products/{id}` için `404` dönmüyor, `POST` doğrulaması yok, `NotificationService` somut sınıf, `ecommerce.db` repoda takipli (bu commit'te de değişti).

### 2026-12-21

**Konu: Tam CRUD, Unit of Work deseni, DTO (`CreateProductRequest`) ve FluentValidation ile doğrulama**

- **CRUD tamamlandı** (`ProductsController` + `IProductService`):
  - `PUT /api/products/{id}`: Gövdedeki `Product.Id` ile rota `id`'si eşleşmezse `400` döner. Servis, `IsExistsAsync` ile ürünün varlığını kontrol eder; yoksa `null` döner, varsa `Update` + `SaveChangesAsync` çağrılır.
  - `DELETE /api/products/{id}`: Ürün bulunursa silinir ve `204 NoContent` döner; bulunamazsa `400` döner.
  - `IRepository<T>`'a `IsExistsAsync(int id)` eklendi (`Set.AnyAsync(x => x.Id == id)`). Bunun için `IEntity` içine `int Id { get; set; }` eklendi; 12-18'de not edilen "`IEntity`'de `Id` tanımlı değil" eksiği kapandı.
  - Güncellemede (yorum satırında bırakılan alternatif) change tracking sayesinde kayıt önce okunup alanları tek tek atanabilir; mevcut kod ise `Update(product)` ile tüm entity'yi işaretler.
- **Unit of Work deseni:** Tek bir iş birimindeki tüm değişiklikleri **tek seferde ve tek transaction'da** kaydetmek için kullanılır.
  - `IUnitOfWork` (`Domain/Contracts`): `ProductRepository`, `CategoryRepository`, `CustomerRepository` ve `SaveChangesAsync()`.
  - `UnitOfWork` (`Infrastructure/Repositories`): Aynı `AppDbContext` örneğini paylaşan repository'leri **lazy initialization** (`??=`) ile oluşturur; kullanılmayan repository maliyet yaratmaz.
  - `Repository<T>` içindeki `AddAsync`, `Update` ve `Delete` artık `SaveChanges` **çağırmaz** (12-18'de not edilen sync/async `SaveChanges` tutarsızlığı kapandı); kaydetme sorumluluğu `uow.SaveChangesAsync()` ile servise geçti.
  - `ProductService` artık `IProductRepository` yerine `IUnitOfWork` alır; `Program.cs`'te `AddScoped<IUnitOfWork, UnitOfWork>()` kaydı eklendi, `IProductRepository` kaydı kaldırıldı (repository'lere yalnızca UoW üzerinden erişilir).
- **DTO – `CreateProductRequest`:** `POST /api/products` artık `Product` entity'sini değil, `record CreateProductRequest(Name, Sku, Price, Stock, CategoryId)` modelini alır (`ECommerce.Application/Requests`). `Id` istemciden gelmez; `ProductService.CreateAsync` isteği `Product`'a eşler. Böylece entity doğrudan API modeli olarak kullanılmaz (12-17'deki DTO önerisi uygulandı).
- **Doğrulama – FluentValidation:**
  - İlk adımda record parametresine `[Required]` (Data Annotations) eklendi; ardından doğrulama kuralları ayrı bir sınıfa taşınarak bu öznitelik kaldırıldı.
  - `FluentValidation` ve `FluentValidation.DependencyInjectionExtensions` (12.2.0) paketleri `Application` projesine eklendi.
  - `CreateProductRequestValidator : AbstractValidator<CreateProductRequest>`: `Name` boş olamaz, 2–200 karakter; `Price > 0`; `Stock >= 0`. Mesajlar `WithMessage` ile Türkçe verilir.
  - `AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>()` ile assembly'deki tüm validator'lar DI'a kaydedilir; controller `IValidator<CreateProductRequest>` enjekte eder.
  - `Create` içinde `ValidateAsync` çağrılır; geçersizse `400 BadRequest` ve `{ PropertyName, ErrorMessage }` listesi döner. Doğrulama servise/DB'ye ulaşmadan, controller girişinde yapılır.
- **Migration (`what_change`):** `OrderItems → Products` yabancı anahtarı `NoAction` yerine `Cascade` olarak güncellendi (SQLite'ta veritabanı dosyası `ecommerce.db` yeniden değişti). Bunun sebebi `AppDbContext`'te bu ilişkinin Fluent API tanımının yorum satırına alınmasıdır; EF Core artık `OrderItem.Product` navigation'ından kurallı ilişkiyi kendisi çıkarır ve varsayılan davranış `Cascade`'dir.

#### Dikkat edilecek noktalar / sonraki adımlar

- **Cascade riski:** Bir ürün silindiğinde ona ait **tüm sipariş kalemleri de silinir** (geçmiş siparişlerin toplamı bozulur). 12-16'daki "sipariş geçmişini koruma" amacı için ilişki `Restrict`/`NoAction` olarak geri alınmalı (yorum satırındaki kodda `Restrict` yazılmış, ancak kapalı). Ayrıca migration adı (`what_change`) anlamsız; `DeleteBehavior` değişikliğini anlatan bir ad tercih edilmeli.
- **`Delete` ve `GetById`:** `GET /api/products/{id}` hâlâ bulunamayan ürün için `200` + boş gövde döner; `DELETE` ise bulunamayan ürün için `404` yerine `400` döner. İkisi de `NotFound()` olmalı.
- **`PUT` doğrulaması yok:** Yalnızca `POST` FluentValidation'dan geçer; `PUT` hâlâ `Product` entity'sini alır ve doğrulanmaz (ör. `UpdateProductRequest` + validator). Ayrıca `UpdateAsync` imzası `Task<Product>` ama `null` dönebilir (`Task<Product?>` olmalı); controller `null` için `200 OK` döner, `404` dönmelidir.
- **`Category` varlığı:** Geçersiz `CategoryId` hâlâ doğrulanmıyor; validator'a `CategoryId > 0` ve `IsExistsAsync` kontrolü eklenebilir. `Sku` için de kural yok (boş olabilir, `unique index` ihlali 500 üretir).
- **`UnitOfWork.Dispose`:** `AppDbContext` DI container'ı tarafından yönetildiğinden `db.Dispose()` çağrısı gereksizdir; ayrıca `IUnitOfWork` `IDisposable` değildir. Nullable uyarıları da vardır (`private IProductRepository productRepository;` → `?`).
- **Hata mesajı:** `CreateProductRequest` içindeki kaldırılan `[Required]` mesajında yazım hatası vardı (`zounludur`); validator mesajlarında bu tür hatalara dikkat edilmeli.
- **Önceki notlar hâlâ geçerli:** `NotificationService` somut sınıf, `Search`'teki `StringComparison.OrdinalIgnoreCase` çevrilememe riski, `GetById`'nin `FindAsync` ile izlenen nesne döndürmesi, `GetProductsWihCategoryAsync` yazım hatası, `ecommerce.db` repoda takipli.

### 2026-12-22

**Konu: Veritabanına bakan doğrulama kuralları, yanıt DTO'ları ve Mapster ile nesne eşleme**

- **FluentValidation – veritabanına bakan kurallar** (`CreateProductRequestValidator`):
  - Validator artık constructor'dan `IUnitOfWork` alır; DI, validator'ın bağımlılıklarını da çözer.
  - `CategoryId`: `MustAsync` + `CategoryRepository.IsExistsAsync` ile kategorinin varlığı kontrol edilir.
  - `Sku`: boş olamaz, `^[A-Z0-9-]{4,20}$` biçimine uymalı ve başka bir üründe kullanılmıyor olmalı (benzersizlik).
  - `MustAsync` içeren validator'lar `ValidateAsync` ile çalıştırılmalıdır (controller zaten böyle yapıyor).
- **Yanıt DTO'ları** (`ECommerce.Application/Responses`): İstemciye entity yerine yalnızca ihtiyaç duyulan alanlar döndürülür.
  - `ProductDetailsResponse(Id, Name, Sku, Price, Stock, CategoryName)`: `GET /api/products/getByCategory/{categoryId}` bunu döner.
  - `ProductCommandResponse` (aynı alanlar, `ProductCreatedResponse.cs` dosyasında): `CreateAsync` ve `UpdateAsync` dönüş tipi.
  - `UpdateProductRequest(Id, Name, Sku, Price, Stock, CategoryId)`: `UpdateAsync` artık `Product` yerine bunu alır.
- **Mapster:** Elle yazılan alan atamaları yerine `Adapt<T>()` kullanılır (eski kod karşılaştırma için yorum satırında).
  - Paketler: `Mapster` ve `Mapster.DependencyInjection` (10.0.16).
  - Aynı ad ve uyumlu tipteki alanlar için yapılandırma gerekmez. `Category.Name → CategoryName` de adlandırma kuralıyla (flattening) kendiliğinden eşlenir.
  - Özel kural gerektiğinde `IRegister` yazılır: `ProductMapping`, `Stock > 15` ise `"GREEN"`, değilse `"RED"` olacak şekilde `Product → ProductStockLevel` eşler.
  - Bu kuralı devreye alan satırlar `Program.cs`'te şimdilik **yorum satırında**; `ProductStockLevel` de henüz hiçbir yerde kullanılmıyor.
- **`IProductService` üzerine tartışma:** Şu anki yaklaşımda her yeni özellik aynı arayüze yeni bir metot ekliyor. Alternatif yaklaşım sonraki derste ele alınacak.

#### Dikkat edilecek noktalar / sonraki adımlar

- **Derleme hatası giderildi:** `ProductsController.UpdateAsync` artık `Product` yerine `UpdateProductRequest` alıyor; servis imzasıyla uyumsuzluktan doğan `CS1503` hatası kapandı.
- Güncel kodda gözlenen davranışlar:
  - `PUT` ile var olmayan bir ürün güncellenmek istendiğinde `204` döner; `404 NotFound()` olmalı.
  - `PUT` yanıtında `categoryName` `null` gelir; `Category` navigation'ı yüklenmediği için. `CreateAsync` da `Category`'yi yüklemediğinden `POST` yanıtında (`201`) da aynı durum görülür.
- **`PUT` doğrulaması hâlâ yok:** `UpdateProductRequest` için validator yazılmalı. SKU benzersizlik kuralı güncellenen ürünün kendisini hariç tutmalı.
- **SKU mesajı:** Uzunluk (4–20) hatalı olduğunda da mesaj yalnızca izin verilen karakterleri söylüyor.
- **Yorum ile kod uyumsuz:** `ProductStockLevel` yorumunda eşik 10, `ProductMapping`'de 15.
- **Adlandırma:** `ProductCommandResponse`, `ProductCreatedResponse.cs` dosyasında; dosya adı sınıf adıyla aynı olmalı.
- **Önceki günden:** `CategoryId` ve `Sku` doğrulama eksikleri `POST` için kapandı. Diğer notlar (`Cascade` silme, `GetById`/`DELETE` durum kodları) geçerliliğini koruyor. Düzeltme: bulunamayan üründe `GET /api/products/{id}` `200` + boş gövde değil, `PUT`'taki gibi `204` döner (`Ok(null)`); yine de `404` olmalı.

### 2026-12-23

**Konu: Vertical Slice yaklaşımı → CQRS, Mediator ve Pipeline Behavior desenleri → MediatR; ayrıca sayfalama**

Anlatım sırası: **önce paradigma, sonra paradigmanın getirdiği desenler, en son bu desenleri kolaylaştıran kütüphaneler.**

#### 1. Paradigma: Vertical Slice

12-22'de açılan `IProductService` tartışmasının devamı:

| | Yeni bir özellik demek... | Sonucu |
| --- | --- | --- |
| **Önceki yaklaşım** (yatay katman / servis) | `IProductService`'e yeni bir metot | Arayüz ve sınıf sürekli büyür, her özellikte mevcut kod değişir (SRP ve OCP zorlanır). |
| **Vertical Slice** | Yeni bir sınıf kombinasyonu (istek + handler + yanıt) | Her özellik kendi diliminde yaşar; servis arayüzünü büyütmeden eklenir (controller'a endpoint, gerekirse repository'ye sorgu eklenir). |

Dilimler `ECommerce.Application/Features/<Alan>/...` altında toplanır:

```
Features/Products/
├── Commands/CreateProductCommand/   CreateProductCommandHandler
└── Queries/
    ├── GetProduct/                  GetProductByIdRequest (+ ProductResponse), GetProductByIdHandler
    └── GetProductList/              GetProductListRequest (+ PagedResult<T>), GetProductListQueryHandler
```

#### 2. Paradigmanın getirdiği desenler

- **CQRS (Command Query Responsibility Segregation):** Veriyi değiştiren işlemler (**Command**) ile veriyi okuyan işlemler (**Query**) ayrı sınıflara ayrılır. Burada ayrım yalnızca kod düzeyindedir; veritabanı ve `IUnitOfWork` ortaktır.
- **Request / Handler:** Her kullanım senaryosunun bir istek nesnesi (`record`) ve onu işleyen tek bir handler'ı vardır. İlk adımda `CreateProductCommandHandler` elle yazılmış bir `Handle` metoduyla doğrudan kullanıldı.
- **Mediator:** Controller handler'ları tek tek tanımaz; isteği aracıya gönderir, aracı doğru handler'ı bulur. Böylece her yeni dilim için controller'a yeni bir bağımlılık eklenmez.
- **Pipeline Behavior:** Doğrulama gibi her isteği ilgilendiren işler (cross-cutting concern) handler'dan önce çalışan ortak bir halkaya alınır. Middleware pipeline'ının uygulama katmanındaki karşılığıdır.

```
Controller → mediator.Send(request) → ValidationBehavior → Handler → IUnitOfWork → DB
                                              └─ hata varsa ValidationException → ExceptionHandlingMiddleware → 400
```

#### 3. Desenleri kolaylaştıran kütüphaneler

- **MediatR** (15.0.0, `Application` projesi):
  - `IRequest<TResponse>`: istek modeli, dönüş tipini de belirtir (`CreateProductRequest : IRequest<ProductCommandResponse>`).
  - `IRequestHandler<TRequest, TResponse>`: isteği işleyen sınıf.
  - `IMediator.Send`: controller'ın kullandığı tek giriş noktası.
  - `IPipelineBehavior<TRequest, TResponse>`: `next()` çağrılmadan önce ve sonra araya girmeyi sağlar.
  - Kayıt (`Program.cs`): `AddMediatR` içinde `RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>()` ve `AddOpenBehavior(typeof(ValidationBehavior<,>))`.
  - Lisans: MediatR 13 ve sonrası ikili (ticari / açık kaynak) lisanslıdır; kurumsal projede kullanmadan önce koşullar kontrol edilmeli.
- **FluentValidation:** `ValidationBehavior`, isteğe ait tüm `IValidator<TRequest>`'leri alıp sırayla çalıştırır. Controller'daki elle doğrulama kodu kaldırıldı (yorum satırında duruyor).
- **Mapster:** Handler'larda entity ↔ istek/yanıt dönüşümü `Adapt<T>()` ile yapılır.
- **Hata yanıtı:** `ExceptionHandlingMiddleware`, `ValidationException`'ı ayrıca yakalar; hataları alan adına göre gruplayıp `Results.ValidationProblem` (`400`) döner.

#### Sayfalama (Pagination)

- Yeni endpoint: `GET /api/products/paginate?page=1&pageSize=5`.
- `page` en az 1, `pageSize` 1–100 aralığına çekilir (`Math.Max`, `Math.Clamp`); istemci tüm tabloyu tek seferde isteyemez.
- `IProductRepository.ListPagedAsync`: toplam kayıt sayısını (`CountAsync`) ve istenen sayfayı (`OrderBy(Id)` → `Skip` → `Take`) döner. Sıralama olmadan `Skip`/`Take` sonucu tutarlı olmaz. İstenen sayfa toplamın dışındaysa ikinci sorgu çalıştırılmaz.
- Yanıt `PagedResult<T>(Items, Page, PageSize, TotalCount)` biçimindedir.

#### Dikkat edilecek noktalar / sonraki adımlar

- **Bulunamayan ürün `500` döner:** `GetProductByIdHandler` `ArgumentException` fırlatır, middleware bunu genel hata sayar. Özel bir `NotFoundException` yazılıp `404`'e eşlenmeli (12-22'deki `204` davranışının yerini aldı).
- **Geçiş henüz kısmi:** `POST`, `GET {id}` ve `paginate` MediatR kullanır; `GET /api/products`, `getByCategory`, `PUT` ve `DELETE` hâlâ `IProductService` üzerinden çalışır. Bu yüzden `PUT` hâlâ doğrulanmaz. Servisteki `CreateAsync` ve `GetProductAsync` artık controller'dan çağrılmıyor.
- **Dilimler tam bağımsız değil:** `CreateProductRequest` (`Requests/`) ve validator'ı (`Validators/`) dilimin dışında; liste sorgusu `ProductResponse`'u `GetProduct` diliminden alıyor.
- **Gereksiz join:** `ListPagedAsync` `Include(p => p.Category)` yapıyor, ancak `ProductResponse` kategori bilgisini kullanmıyor.
- **İsimlendirme:** `GetProductByIdHandler` / `GetProductListQueryHandler` ve `...Request` adları tutarlı hâle getirilebilir (`...Query`, `...Command`).

### 2026-12-24

**Konu: Kimlik doğrulama – `[Authorize]`, cookie'den JWT'ye geçiş, token üretimi**

- **Kimlik doğrulama şeması:** İlk adımda `AddAuthentication(...).AddCookie()` ile cookie tabanlı başlandı, ardından REST API'ye uygun olan **JWT Bearer**'a geçildi (`AddJwtBearer()`). İstemci token'ı her istekte `Authorization: Bearer <token>` başlığıyla gönderir; sunucu oturum durumu tutmaz.
- **`[Authorize]`:** `POST /api/products` artık anonim kullanıcılara kapalı. Diğer endpoint'ler açık.
- **JWT yapısı** (`Auth/IJwtService.cs`, `JwtService`):
  - `SecurityTokenDescriptor` + `JsonWebTokenHandler` ile `HmacSha256` imzalı token üretilir; ömrü 15 dakikadır.
  - `Issuer`, `Audience` ve imza anahtarı tanımlanır.
  - Claim'ler: `sub`, `email`, `name`, `birthdate`, `role`. Token imzalıdır ama şifreli değildir; içine gizli bilgi konmamalı.
- **Kullanıcılar:** `AppUser` record'u, `AppRoles` (`Admin`, `Customer`) ve bellekte çalışan `InMemoryUserService` (`Singleton`, üç örnek kullanıcı). Uygulama yeniden başlayınca eklenen kullanıcılar kaybolur.
- **Giriş dilimi** (`Features/Auth/Login`): `LoginRequest` → `LoginRequestHandler` → `AuthResponse(Token, Expires)`. Endpoint: `POST /api/auth`.
- **Kayıt dilimi** (`Features/Auth/Register`): `RegisterRequest` ve handler'ı yazıldı, yeni kullanıcıya `Customer` rolü verilir.

#### Dikkat edilecek noktalar / sonraki adımlar

Aşağıdaki `401`, `500` ve `404` durumları çalışan uygulamada gözlendi.

- **Geçerli token da reddediliyor:** `POST /api/products`, girişten alınan token ile de `401` döner (`The signature key was not found`). `AddJwtBearer()`'a `TokenValidationParameters` verilmemiş; `JwtService`'teki `Issuer`, `Audience` ve `SigningKey` doğrulama tarafında da tanımlanmalı. Bu yapılana kadar ürün eklenemez.
- **Hatalı şifre `500` döner:** `LoginRequestHandler` `ArgumentException` fırlatıyor; `401` olmalı.
- **Kayıt endpoint'i yok:** `AuthController`'da yalnızca giriş var; `POST /api/auth/register` `404` döner.
- **`PUT` ve `DELETE` korumasız:** `[Authorize]` yalnızca `POST`'ta.
- **İmza anahtarı kodda:** Koddaki yorumda da belirtildiği gibi user-secrets veya ortam değişkenine taşınmalı.
- **Düz metin şifre:** Örnek amaçlı; gerçek projede şifreler hash'lenmeli (ör. ASP.NET Core Identity).
- **`AddUser`:** Aynı e-posta ile tekrar kayıt engellenmiyor; `Singleton` içindeki `List<T>` eşzamanlı isteklerde güvenli değil.

### 2026-12-25

**Konu: JWT doğrulama, rol ve policy tabanlı yetkilendirme, özel requirement/handler, OpenAPI'de Bearer desteği**

#### Kimlik doğrulamanın tamamlanması

- **`TokenValidationParameters`:** `AddJwtBearer` içinde `Issuer`, `Audience`, ömür ve imza anahtarı doğrulaması `JwtService`'teki değerlerle tanımlandı; yalnızca `HmacSha256` kabul edilir. 12-24'teki "geçerli token da `401` alıyor" sorunu kapandı.
- **Claim adları:** `MapInboundClaims = false` ile claim adları token'daki gibi kalır (`sub`, `role`, `birthdate`); `NameClaimType = "name"` ve `RoleClaimType = "role"` bu yüzden ayrıca belirtilir.
- **Pipeline:** `UseAuthentication()` (sen kimsin?) → `UseAuthorization()` (bunu yapabilir misin?) sırasıyla eklendi.
- **Endpoint'ler:** Giriş `POST /api/auth` yerine `POST /api/auth/login` oldu; `POST /api/auth/register` eklendi (`201` + token).

#### Yetkilendirme

| Yöntem | Örnek | Ne zaman |
| --- | --- | --- |
| Yalnızca giriş şartı | `[Authorize]` | Kim olduğu yeter. Controller'a yazılırsa tüm endpoint'leri kapatır, `[AllowAnonymous]` istisna açar. |
| Rol tabanlı | `[Authorize(Roles = AppRoles.Admin)]` | `POST /api/products` artık yalnızca `Admin`'e açık. |
| Policy tabanlı | `[Authorize(Policy = "MinAge18")]` | Rolle anlatılamayan kurallar. `POST /api/orders` (yeni `OrdersController`). |

- **Policy tanımı** (`AddAuthorization`): `MinAge18` = giriş yapmış olmak + `birthdate` claim'i + `MiniumumAgeRequirement(18)`.
- **Requirement ve Handler** (`Authorization/MinimumAgeHandler.cs`):
  - *Requirement* kuralın verisini taşır (`IAuthorizationRequirement`, burada en küçük yaş).
  - *Handler* kuralı işletir (`AuthorizationHandler<T>`): `birthdate`'ten yaşı hesaplar, uygunsa `context.Succeed(requirement)` çağırır.
  - **Kayıt:** `AddSingleton<IAuthorizationHandler, MinimumAgeHandler>()`. Yalnızca `AddSingleton<MinimumAgeHandler>()` yazılırsa handler hiç çağrılmaz, uygulama hata vermeden açılır ve herkes `403` alır (derste yaşanıp düzeltildi).
- **`401` ve `403` farkı:** `401` = kimlik yok ya da geçersiz; `403` = kimlik var ama yetki yok.

#### OpenAPI / Scalar

- `BearerSecuritySchemeTransformer` (document transformer): dokümana `Bearer` (JWT) güvenlik şemasını ekler.
- `AuthorizeOperationTransformer` (operation transformer): yalnızca `[Authorize]` olan ve `[AllowAnonymous]` olmayan işlemleri bu şemayla işaretler.
- `AddPreferredSecuritySchemes` ile Scalar arayüzünde Bearer önceden seçili gelir; token girilerek korumalı endpoint'ler denenebilir.
- `ECommerce.Api.http`: giriş isteğine `# @name` verilip dönen token `{{token}}` değişkeniyle ürün ekleme isteğinde kullanılır.

#### Dikkat edilecek noktalar / sonraki adımlar

Aşağıdaki `500`, `201` ve `204` durumları çalışan uygulamada gözlendi.

- **`PUT` ve `DELETE` hâlâ korumasız:** Anonim `DELETE /api/products/{id}` ürünü siler (`204`).
- **Kayıtta doğrulama yok:** Boş e-posta/şifre ve gelecekteki doğum tarihi kabul edilir (`201`); aynı e-posta ile ikinci kez kayıt olunabilir. `RegisterRequest` için validator yazılmalı.
- **Doğum tarihi beyana dayalı:** `MinAge18`, kullanıcının kayıtta kendi yazdığı tarihe güvenir.
- **Hatalı şifre hâlâ `500` döner:** `401` olmalı.
- **`Editor` policy'si:** Kullanılmıyor; art arda `RequireRole` çağrıları **VE** anlamına gelir (hem `Admin` hem `Editor`). **VEYA** için `RequireRole("Admin", "Editor")` yazılmalı.
- **Yazım hatası:** `MiniumumAgeRequirement` → `MinimumAgeRequirement`.
- **Önceki notlar hâlâ geçerli:** İmza anahtarı kodda, şifreler düz metin, `InMemoryUserService` içindeki `List<T>` eşzamanlı isteklerde güvenli değil.

### 2026-12-28

**Konu: Özel exception ile global hata yönetimi, ProblemDetails, Serilog ile yapılandırılmış loglama ve Seq**

#### Hata yönetimi

- **Özel exception – `EntityNotFoundException`** (`Application/Exceptions`): `GetProductByIdHandler` artık `ArgumentException` yerine bunu fırlatır.
- **`ExceptionHandlingMiddleware`:** Ayrı `catch` blokları tek bir `catch (Exception)` bloğuna indirildi; yanıt artık `WriteProblemAsync` içinde exception türüne göre `switch` ile üretiliyor:

  | Exception | Yanıt | Log |
  | --- | --- | --- |
  | `ValidationException` | `400` + `ValidationProblem` (alan bazlı hatalar, `traceId`, `instance`) | `Error` |
  | `EntityNotFoundException` | `404` + `{ "message": "..." }` | `Warning` |
  | diğerleri | `500` + `ProblemDetails` (`traceId`, `instance`) | `Error` (stack trace ile) |

  - **ProblemDetails:** Hata yanıtları için standart biçimdir (`Results.Problem` / `Results.ValidationProblem`).
  - Exception'ın adı ve mesajı (`detail`) yalnızca Development ortamında döner (`IWebHostEnvironment`).
  - Response başlamışsa (`HasStarted`) exception yeniden fırlatılır.
  - Böylece 12-23'te not edilen "bulunamayan ürün `500` döner" sorunu `GET /api/products/{id}` için kapandı.

#### Serilog

- **Yapılandırılmış (structured) loglama:** Mesaj şablonundaki `{Method}`, `{Path}` gibi alanlar düz metne gömülmez, ayrı property olarak saklanır; Seq'te bu alanlara göre arama ve filtreleme yapılır.
- **Bootstrap logger:** `CreateBootstrapLogger()` ile host kurulmadan önceki loglar da yazılır; `builder.Host.UseSerilog(...)` ardından yapılandırmayı `appsettings.json`'dan okur.
- **`appsettings.json`:** `Logging` bölümü yerine `Serilog` bölümü geldi.
  - Seviye: varsayılan `Information`; `Microsoft` ve `System` için `Warning`.
  - **Sink'ler** (logun yazıldığı hedefler): `Console`, `File` (`logs/ecommerce-.log`, günlük dosya, son 7 dosya) ve `Seq` (`http://localhost:5341`, container içi adres).
  - Her log kaydına `Application = ECommerce.Api` property'si eklenir.
- **İstek logu:** Elle yazılan `LoggingMiddleware` devre dışı bırakıldı; yerine `UseSerilogRequestLogging()` her istek için tek satır (metot, path, status code, süre) yazar. `EnrichDiagnosticContext` ile bu satıra `UserId` eklenir.
- **`LogContext`:** `using (LogContext.PushProperty("UserId", ...))` bloğu içinde yazılan tüm loglar `UserId` taşır (`Enrich.FromLogContext()` gerekir). Kullanıcı bilgisinin dolu olması için bu middleware `UseAuthentication` / `UseAuthorization`'dan **sonra** gelmelidir.
- Güncel pipeline: `SerilogRequestLogging → RequestTiming → ExceptionHandling → Authentication → Authorization → UserId (LogContext) → endpoint`.

#### Seq ve Dev Container

- Seq, logları toplayıp arayan ve filtreleyen bir log sunucusudur.
- Tek image'lı Dev Container, `docker-compose` yapısına geçirildi: `app` ve `seq` servisleri aynı ağı paylaşır (`network_mode: service:app`), bu yüzden uygulama Seq'e `localhost:5341` ile ulaşır. Arayüz host'ta `http://localhost:5342` adresindedir.

#### Dikkat edilecek noktalar / sonraki adımlar

- **Yanıt biçimi tutarsız:** `EntityNotFoundException` dalı hâlâ `{ "message": "..." }` döner; o da `Results.Problem` ile ProblemDetails biçimine getirilebilir.
- **Hata logunda `UserId` yok:** Exception yakalandığında `LogContext` bloğundan çıkılmış olur; `ExceptionHandlingMiddleware`'in yazdığı satırlar `UserId` taşımaz.
- **Console şablonu:** `outputTemplate` yalnızca mesajı gösterir; `UserId` gibi property'ler Seq'te görülür.
- **Kapanış ve başlangıç hataları:** `app.Run()` `try/catch/finally` içine alınmadığı için başlangıç hataları `Log.Fatal` ile yazılmıyor ve `Log.CloseAndFlush()` çağrılmıyor.
- **Hatalı şifre hâlâ `500` döner:** `401` olmalı.

### 2026-12-29

**Konu: Test yazımı – xUnit ile unit test, Red-Green-Refactor, Moq ile sahte bağımlılıklar ve `WebApplicationFactory` ile integration test**

#### Unit test

- **Test projesi:** `ECommerce.Tests` oluşturulup solution'a eklendi (`xunit`, `FluentAssertions`, `Moq`).
- **AAA kalıbı:** Her test *Arrange* (hazırlık) → *Act* (eylem) → *Assert* (beklenti) adımlarından oluşur.
- **İsimlendirme:** Test adı koşulu ve beklenen sonucu söyler (ör. `Adet_10_Altindaysa_Indirim_Uygulanmaz`).
- **Red-Green-Refactor:** Önce başarısız olan test yazılır, sonra onu geçirecek kod, ardından kod iyileştirilir.
- **İş kuralı – toplu alım indirimi** (`Order.CalculateTotal`): Siparişteki **toplam adet** 10 ve üzeriyse %5 indirim uygulanır; adetler farklı ürünlerden de toplanabilir. `OrderTests` üç senaryoyu doğrular (10 adet, 8 adet, iki üründen 8 + 2).
- **Moq ile izolasyon:** Test edilen sınıf (SUT) gerçek veritabanı yerine sahte `IUnitOfWork` ve repository'lerle çalıştırılır. `Setup(...)` sahte nesnenin ne döneceğini belirler. Constructor'dan arayüz almak (DIP) bunu mümkün kılar.
- **Exception testi:** `ProductService.GetProductAsync` bulunamayan üründe artık `EntityNotFoundException` fırlatır; test `ThrowAsync<EntityNotFoundException>().WithMessage("*26*")` ile doğrular. Servisin bu metodu şu an API'den çağrılmıyor (`GET /api/products/{id}` MediatR handler'ını kullanır).
- **Handler testi:** `CreateProductCommandHandler`'a kategori varlık kontrolü eklendi ve dönüş tipi test edildi.

#### Integration test

- **`WebApplicationFactory<Program>`** (`ECommerceApiFactory`): API bellekte ayağa kaldırılır, testler gerçek HTTP isteği gönderir. Routing, middleware, yetkilendirme, doğrulama ve serileştirme birlikte sınanır.
- **Test ortamı:** SQLite yerine EF Core InMemory kullanılır, ortam adı `Testing` olduğundan `DbSeeder` çalışmaz, log sink'leri kapatılır. InMemory, unique index ve foreign key kısıtlarını **uygulamaz**.
- **Temiz başlangıç:** Her test kendi veritabanı ve sunucu örneğiyle çalışır (`IntegrationTestBase`); test verisi `TestData` sabitlerindedir.
- **Kapsam:** `ping`, auth, products, orders ve shop endpoint'leri; `401` / `403` ve 18 yaş sınırı dahil.
- **Mevcut davranışı sabitleme:** Testler beklenen değil **şu anki** davranışı doğrular; hatalı görünenler kodda `ŞÜPHELİ` yorumuyla işaretlendi. Davranış düzeltildiğinde ilgili test de güncellenmeli.

Kısa tasarım notu: `docs/superpowers/specs/2026-12-29-integration-tests-design.md`. Ders sonunda 45 testin tamamı geçiyor.

#### Dikkat edilecek noktalar / sonraki adımlar

- **Kategori kontrolü çalışmıyor:** `CreateProductCommandHandler` içinde `uow.CategoryRepository.GetById(...)` `await` edilmemiş; dönen `Task` hiçbir zaman `null` olmadığı için exception fırlatılmaz. Handler testi kategoriyi `null` döndürecek şekilde kurduğu hâlde başarılı sonuç beklediğinden hatayı yakalamaz. (API üzerinden geçersiz kategori yine de validator tarafından `400` ile reddedilir.)
- **`POST /api/products` korumasız:** `[Authorize(Roles = AppRoles.Admin)]` yorum satırında; anonim kullanıcı ürün ekleyebiliyor. Yeniden açıldığında ilgili integration testi de güncellenmeli.
- **Testlerin işaretlediği davranışlar:** Hatalı giriş `500` (beklenen `401`), aynı e-posta ile ikinci kayıt `201`, var olmayan ürünü `PUT` `204` ve `DELETE` `400` (beklenen `404`), `PUT` geçersiz fiyat/stok kabul ediyor.
- **İndirim sabitleri:** `10` adet ve `0.05` oranı metodun içinde; isimli sabite ya da ayara taşınabilir.
- **Paket güvenlik uyarısı:** Derleme, `System.Text.Json` 11.0.0 için yüksek önem dereceli güvenlik açığı uyarısı (`NU1903`) veriyor; sürüm kontrol edilmeli.
- **Lisans:** FluentAssertions 8 ve sonrası ticari kullanımda ücretlidir; kurumsal projede kullanmadan önce koşullar kontrol edilmeli.
- **Boş test:** Şablondan kalan `UnitTest1.cs` silinebilir.
