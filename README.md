# MachineMarket

İkinci el sanayi makineleri için B2B pazaryeri e-ticaret uygulaması (bitirme projesi).
Müşteriler makineleri filtreleyip sepete ekler, sipariş verir ve teslim aldıkları ürünleri puanlar.
Yönetici ürün, kategori, sipariş ve yorumları admin panelinden yönetir.

## Teknolojiler

- .NET 10, ASP.NET Core Web API ve ASP.NET Core MVC (Razor, Areas)
- Entity Framework Core 10 (Code First, Migrations) ve PostgreSQL 16 (Docker)
- ASP.NET Core Identity (roller: Admin, User) ve JWT
- Bootstrap 5 ve Bootstrap Icons

## Kurulum

Gereksinimler: .NET 10 SDK ve Docker.

1. **Veritabanı:** `.env.example` dosyasını `.env` adıyla kopyala, sonra:
   ```
   docker compose up -d
   ```
2. **API** (http://localhost:5180):
   ```
   cd MachineMarket.API
   dotnet run
   ```
   Açılışta migration'lar otomatik uygulanır, örnek kategoriler ve ürünler (fotoğraflarıyla) ve admin hesabı otomatik oluşturulur.
3. **MVC** (http://localhost:5292), yeni bir terminalde:
   ```
   cd MachineMarket.MVC
   dotnet run
   ```
   Tarayıcıda http://localhost:5292 adresini aç. API, 5180 portunda çalışıyor olmalı.

## Hesaplar

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@machinemarket.com | Admin123.! |
| Kullanıcı | Kayıt Ol sayfasından oluşturulur | - |

Admin paneli: kullanıcı menüsünden **Yönetim Paneli** (`/Admin`).

## Özellikler

- Üyelik (kayıt, giriş), rol bazlı yetkilendirme, yetkisiz erişim sayfası
- Ürün listeleme, arama, kategori / fiyat / makine durumu filtreleri ve sıralama
- Sepet, ödeme formu (doğrulamalı), sipariş ve sipariş takibi
- Sipariş durumları: Beklemede, Hazırlanıyor, Kargoda, Teslim edildi, İptal edildi (iptalde stok iade edilir)
- Puanlama ve yorum: sadece ürünü sipariş edip **teslim alan** kullanıcı yorum yapabilir (kural API'de uygulanır), yorum düzenlenebilir ve silinebilir
- Ürün fotoğrafı yükleme (jpg, png, webp, en fazla 5 MB)
- Admin paneli: özet, kategori / ürün / sipariş / yorum yönetimi, filtreler

> Ödeme formu gösterim amaçlıdır. Kart bilgileri kaydedilmez ve hiçbir yere gönderilmez, gerçek ödeme alınmaz.

## Mimari

```
MVC (Controller, View)  ->  ApiClient (HttpClient)  ->  Web API
Web API: Controller -> Service (interface) -> Repository (interface) -> AppDbContext -> PostgreSQL
```

## Ödev gereksinimlerinin karşılandığı yerler

| Gereksinim | Nerede |
|---|---|
| Admin paneli | `MachineMarket.MVC/Areas/Admin` |
| Generic Repository Pattern | `MachineMarket.API/Repositories/Interfaces/IRepository.cs`, `Implementations/Repository.cs` (ve ona dayanan `ProductRepository`, `OrderRepository`, `ReviewRepository` vb.) |
| Üyelik sistemi | `AuthController`, `AuthService`, `JwtTokenService` (API); `AccountController` (MVC, cookie) |
| E-ticaret kapsamı | Sepet: `CartController` / `CartService`; ödeme formu: `Views/Orders/Checkout.cshtml`; ürün filtreleme: `Views/Products/Index.cshtml`; sipariş ve yorum servisleri |
| SOLID | Interface'ler `Services/Interfaces` ve `Repositories/Interfaces`, bağımlılık enjeksiyonu `Program.cs` |
| Frontend | Razor görünümleri, Bootstrap 5, `wwwroot/css/site.css` |
| EF Core | `Data/AppDbContext.cs`, `Migrations/` (Code First, Npgsql) |
| Web API | `MachineMarket.API/Controllers` (Products, Categories, Cart, Orders, Reviews, Auth, Uploads) |

## Notlar

- Bu depodaki veritabanı şifresi, JWT anahtarı ve admin şifresi **sadece yerel geliştirme** içindir. Gerçek bir ortama alınacaksa ortam değişkenleri ile değiştirilmelidir (örneğin `Jwt__Key`, `ConnectionStrings__DefaultConnection`).
- Yüklenen ürün fotoğrafları `MachineMarket.API/wwwroot/uploads/products` klasöründe tutulur.
