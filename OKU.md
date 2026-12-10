# PetroTakip
Akaryakıt istasyonu takip uygulaması (C# WinForms + SQL Server).

> ⚠️ **Gereksinim:** SQL Server 2022 ve SSMS 2022 kurulu olmalıdır.
> (Veritabanı scripti SQL Server 2022 uyumluluk seviyesi ile hazırlanmıştır.)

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
| LocalDB | `(localdb)\MSSQLLocalDB` |
| Bilgisayar adıyla | `DESKTOP-ABC123` veya `DESKTOP-ABC123\SQLEXPRESS` |

Örnek:
```csharp
@"Server=DESKTOP-ABC123\SQLEXPRESS;Database=PetroTakip;Integrated Security=True;TrustServerCertificate=True;"
```

## Uygulamaya Giriş

### Hızlı giriş (veritabanıyla uğraşmadan)
Hazır bir yönetici hesabı tanımlıdır, doğrudan bununla giriş yapabilirsin:

| Kullanıcı adı | Şifre |
|---|---|
| `admin` | `admin` |

### Kendi hesabınla giriş (isteğe bağlı)
Kendi adına bir kullanıcı adı ve şifre tanımlamak istersen:

1. SSMS'te yeni sorgu penceresi açıp şunu çalıştır:

```sql
USE PetroTakip;
SELECT * FROM Personel;
```

2. Sonuçlarda **kendi adının** olduğu satırı bul ve `personel_id` değerine bak.

3. Aşağıdaki kodlarda `1002` yazan yere **kendi id'ni**, `necati123` yazan yere de istediğin kullanıcı adı ve şifreyi yaz:

```sql
-- Kullanıcı adı
UPDATE Personel
SET personel_kullanici_ad = N'necati123'
WHERE personel_id = 1002;
```

```sql
-- Şifre (SHA-256 ile şifrelenerek kaydedilir)
UPDATE Personel
SET personel_sifre = HASHBYTES('SHA2_256', N'necati123')
WHERE personel_id = 1002;
```

4. Uygulamayı açıp belirlediğin kullanıcı adı ve şifre ile giriş yap.

> Not: Kullanıcı adı her personelde farklı olmalıdır (aynı kullanıcı adı iki kişiye verilemez).
> Kullanıcı adı ve şifre aynı olmak zorunda değildir, örnekte kolaylık olsun diye aynı yazılmıştır.
