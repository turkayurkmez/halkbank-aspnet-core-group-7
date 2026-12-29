# Endpoint integration testleri (kısa tasarım)

**Amaç:** `ECommerce.Api` içindeki 13 endpoint'i (`/ping`, auth, products, orders, shop) gerçek HTTP istekleriyle test etmek.
**Kapsam dışı:** Development'a özel OpenAPI/Scalar sayfaları, API kodunda değişiklik, veritabanı kısıtlarının doğrulanması.

**Yaklaşımlar**
- `WebApplicationFactory` + EF Core InMemory (seçildi): paketler hazır, hızlı; unique index ve foreign key uygulanmaz.
- `WebApplicationFactory` + SQLite in-memory: kısıtlar da uygulanır; ek kurulum gerekir ve InMemory paketi boşa çıkar.

**Kararlar:** Testler mevcut davranışı doğrular, şüpheli davranışlar yorumla işaretlenir.
Her test temiz bir veritabanıyla başlar, Serilog sink'leri kapatılır, testler `app` container'ında koşar.
