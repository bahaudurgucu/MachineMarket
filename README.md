# MachineMarket

Bitirme projesi: ikinci el sanayi makinelerinin satıldığı bir e-ticaret sitesi.

Müşteri makineleri filtreleyip sepete ekler, sipariş verir ve teslim aldığı ürünü puanlar.
Yönetici (admin) ürünleri, kategorileri, siparişleri ve yorumları yönetir.

## Nasıl çalıştırılır?

Bilgisayarda **.NET 10 SDK** ve **Docker** kurulu olmalı. Üç terminal adımı yeterli:

1. **Veritabanını başlat** (proje klasöründe):
   ```
   docker compose up -d
   ```
2. **API'yi başlat:**
   ```
   cd MachineMarket.API
   dotnet run
   ```
3. **Siteyi başlat** (yeni bir terminalde):
   ```
   cd MachineMarket.MVC
   dotnet run
   ```

Sonra tarayıcıda **http://localhost:5292** adresini aç.
(API http://localhost:5180 adresinde çalışır. Veritabanı tabloları ve örnek ürünler ilk açılışta kendiliğinden oluşur.)

## Giriş bilgileri

| Hesap | E-posta | Şifre |
|---|---|---|
| Admin | admin@machinemarket.com | Admin123.! |
| Test müşterisi | tester@machinemarket.com | Tester123 |

Admin ile giriş yapınca sağ üstteki isim menüsünden **Yönetim Paneli**'ne girilir.

## Neler var?

- Üye olma ve giriş yapma
- Ürünleri arama, kategori / fiyat / durum filtreleri ve sıralama
- Sepet, ödeme formu ve sipariş verme
- Sipariş takibi (Beklemede, Hazırlanıyor, Kargoda, Teslim edildi, İptal)
- Teslim alınan ürüne puan verme ve yorum yazma
- Ürün fotoğrafı yükleme
- Admin paneli: özet, kategori, ürün, sipariş ve yorum yönetimi

Not: Ödeme formu sadece gösterim içindir, gerçek ödeme alınmaz ve kart bilgisi kaydedilmez.

## Kullanılan teknolojiler

.NET 10 (Web API + MVC), Entity Framework Core, PostgreSQL (Docker), ASP.NET Identity ve JWT, Bootstrap 5.

## Ödev maddeleri nerede?

| Madde | Yeri |
|---|---|
| Admin paneli | `MachineMarket.MVC/Areas/Admin` |
| Generic Repository | `MachineMarket.API/Repositories` (`IRepository`, `Repository`) |
| Üyelik sistemi | `MachineMarket.API` içinde `AuthController`, `AuthService` |
| E-ticaret (sepet, ödeme formu, filtreleme) | Sepet: `CartController`; ödeme formu: `Views/Orders/Checkout.cshtml`; filtreleme: `Views/Products/Index.cshtml` |
| SOLID | `Services/Interfaces` ve `Repositories/Interfaces`, bağımlılıklar `Program.cs`'te verilir |
| Frontend | `MachineMarket.MVC/Views`, Bootstrap 5 |
| EF Core | `MachineMarket.API/Data/AppDbContext.cs`, `Migrations` |
| Web API (CRUD) | `MachineMarket.API/Controllers` (ürün, kategori, sipariş, yorum, sepet) |

## Proje yapısı

```
MachineMarket.API   -> Web API (Controller -> Service -> Repository -> Veritabanı)
MachineMarket.MVC   -> Site ve admin paneli (API'ye istek atar)
```
