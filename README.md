# Otel Rezervasyon Sistemi

Oda, misafir, rezervasyon, ek hizmet ve fatura işlemlerini yöneten C# Windows Forms + EF Core masaüstü uygulaması (Nesneye Yönelik Programlama II ve Görsel Programlama II final projesi).

## Ekip

| Ad Soyad | Modül |
|---|---|
| Arda Çağdaş Elmalı | Oda Modülü |
| Mümin Yılmazer | Rezervasyon Modülü |
| Taha Andız | Hizmet-Fatura-Rapor Modülü |

## Gereksinimler

- Visual Studio 2026 (sürüm 18.x, ".NET masaüstü geliştirme" iş yükü). Proje `net10.0-windows` hedeflediği için Visual Studio 2022 ile derlenemez.
- Derlemek için .NET 10 SDK (`global.json` .NET 10 SDK'sını seçer; makinede yoksa daha yeni bir SDK ile de derlenir).
- Çalıştırmak için .NET 10 Desktop Runtime (SDK ile birlikte gelir). Sadece .NET 11 kurulu makinede uygulama açılmaz.
- SQL Server (Express/Developer) veya LocalDB
- İlk derlemede internet bağlantısı (EF Core paketleri NuGet'ten indirilir).

## Çalıştırma

1. `HotelReservation.sln` dosyasını Visual Studio ile açın.
2. F5 tuşuna basın.

## İlk açılış

Uygulama sırayla `.`, `.\SQLEXPRESS` ve `(localdb)\MSSQLLocalDB` sunucularını dener ve ilk bağlanabildiğini kullanır. `HotelReservationDb` veritabanını kendisi oluşturur ve örnek veriyi (resimli odalar dahil) yükler. Sunucu bulunamazsa uygulama adını sorar ve `server.txt` dosyasına kaydeder (exe'nin yanında; bir sonraki açılışta önce bu ad denenir). Sunucu adı penceresinde "Vazgeç" denirse uygulama kapanır.

## Veritabanını sıfırlama

Model değişirse `EnsureCreated` mevcut tabloları güncellemez. Bu durumda SSMS'te `HotelReservationDb` → Delete ("Close existing connections" işaretli) yapıp uygulamayı yeniden açın; veritabanı yeniden oluşturulur.

Alternatif: `sqlcmd -S . -E -C -Q "DROP DATABASE HotelReservationDb"`

## Klasör yapısı

```
HotelReservation.sln
HotelReservation/
├─ Models/                Entity sınıfları, enum'lar
├─ Interfaces/            Arayüzler
├─ Data/                  AppDbContext, seed verisi
├─ Repositories/          Veri erişimi
├─ Services/              İş kuralları
├─ Helpers/               Yardımcı sınıflar
├─ Forms/                 Ekranlar
└─ Resources/Rooms/       Örnek oda fotoğrafları
```

## Teslim notu

Teslim zip'ine `bin`, `obj`, `.vs` ve `.git` klasörleri dahil edilmez.
