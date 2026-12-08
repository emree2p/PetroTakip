# PetroTakip
Akaryakıt istasyonu takip uygulaması (C# WinForms + SQL Server).

> ⚠️ **Gereksinim:** SQL Server 2022 kurulu olmalıdır.

## Kurulum
1. SSMS'i açıp sunucuya bağlan, `PetroTakip.sql` dosyasını açıp çalıştır (Execute).
2. `Projem/VeriTabani.cs` içindeki bağlantı cümlesini düzenle:

```csharp
// VERİTABANI BAĞLANTISI
public static string Baglanti =
    @"Server=localhost;Database=PetroTakip;Integrated Security=True;TrustServerCertificate=True;";
```

3. Projeyi Visual Studio'da açıp çalıştır.

## Bağlantı Hatası Alırsan
Varsayılan olarak `Server=localhost` yazılıdır. Bağlantı hatası alırsan `Server=` değerine
bilgisayarında kurulu olan SQL Server'ın adını yazmalısın.
Sunucu adını SSMS açılışındaki **"Server name"** kutusundan görebilirsin.

| Kurulum türü | Server değeri |
|---|---|
| Varsayılan örnek | `localhost` veya `.` |
| SQL Server Express | `.\SQLEXPRESS` veya `localhost\SQLEXPRESS` |
| Bilgisayar adıyla | `DESKTOP-ABC123` veya `DESKTOP-ABC123\SQLEXPRESS` |

Örnek:
```csharp
@"Server=DESKTOP-ABC123\SQLEXPRESS;Database=PetroTakip;Integrated Security=True;TrustServerCertificate=True;"
@"Server=DESKTOP-ABC123;Database=PetroTakip;Integrated Security=True;TrustServerCertificate=True;"


```
