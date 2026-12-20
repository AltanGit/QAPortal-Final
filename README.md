# QAPortal

## Proje Tanıtım Videosu

[▶ YouTube üzerinden izle](BURAYA_VIDEO_LINKINI_YAPISTIR)

**Altan Duran · İnternet Programcılığı I · Soru ve Cevap Portalı**

Bir yazılım sorusunu yayın onayından kabul edilen yanıta kadar takip eden ASP.NET Core MVC uygulaması. Üyeler kendi içeriklerini yönetir. Yöneticiler yayın sırasını, bildirimleri ve hesap yetkilerini ayrı bir panelden denetler.

[Kurulum](#kurulum) · [Kod yapısı](#kod-yapısı) · [Sunum ve değerlendirme](docs/Sunum.md) · [GitHub ve YouTube](docs/Teslim.md)

## Kurulum

1. Visual Studio 2022'de **ASP.NET ve web geliştirme** iş yükü, .NET 8 SDK ve SQL Server Express LocalDB bileşeninin kurulu olduğunu doğrula. İlk paket geri yüklemesinde internet gerekebilir.
2. ZIP'i tamamen çıkar. `QAPortal.sln` dosyasını aç. Başlangıç projesi `QAPortal` olmalı. Üst çubuktan **http** profilini seçip **Ctrl+F5** ile başlat.
3. İlk açılışta EF Core, `(localdb)\MSSQLLocalDB` üzerinde `QAPortalFinalDb` veritabanını oluşturur. İki migration sırayla uygulanır. Kategoriler, etiketler, örnek sorular ve yanıtlar eklenir. Elle yeni bir migration oluşturma.
4. [Giriş yap](http://localhost:5116/Account/Login) bağlantısına tıkla. İlk giriş yerel geliştirme ortamında [yönetici kurulumuna](http://localhost:5116/Account/Setup) yönlendirir. **admin** hesabının parolasını burada sen belirlersin. Parola en az 8 karakter olmalı ve büyük harf, küçük harf, rakam ve özel karakter içermeli. Kurulumdan sonra yönetim paneli açılır. Bu ekran ikinci kez kullanılamaz.
5. Üye akışı için gizli bir pencerede [Üye ol](http://localhost:5116/Account/Register) ekranını aç. İkinci hesabı oluştur. Örnek içerik yazarlarının ortak giriş parolası yoktur.

Terminalden çalıştırmak için çözümün bulunduğu dizinde şu komutları uygula.

```powershell
dotnet restore QAPortal.sln
dotnet build QAPortal.sln -c Release
dotnet run --project QAPortal --launch-profile http
```

Uygulama [localhost:5116](http://localhost:5116) üzerinde açılır. HTTPS profili için adres [localhost:7128](https://localhost:7128) olur. WebSocket bağlantısı için doğrudan Kestrel profilini kullan.

### Bağlantı sorunu yaşarsan

PowerShell'de `sqllocaldb info` ve ardından `sqllocaldb start MSSQLLocalDB` çalıştır. Komut bulunamazsa Visual Studio Installer'daki SQL Server Express LocalDB bileşenini kontrol et. Örneği silme. Alternatif olarak SQL Server Express kuruluysa geçerli örnek adınla aşağıdaki yöntemi kullan.

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=.\SQLEXPRESS;Database=QAPortalFinalDb;Trusted_Connection=True;TrustServerCertificate=True;'
dotnet run --project QAPortal --launch-profile http
```

Bu komut yalnızca mevcut terminal oturumunu etkiler. Yerel geliştirme dışındaki ilk kurulumda `Bootstrap__AdminPassword` değerini ortamın gizli ayarlarından ver. İlk kurulumdan sonra kaldır. Parolaları kaynak koduna, depoya veya videoya koyma. Canlı ortam için HTTPS, uygun SQL Server sertifikası ve sınırlı yetkili bir veritabanı hesabı kullan.

### Vize sürümünü koruma

Varsayılan ayarlar vize veritabanı `QAPortalDb` üzerinde değişiklik yapmaz. Yeni veritabanında temiz başlangıç yapılır. Vize verisini taşımak istersen önce yedek alıp bir kopyaya geri yükle. Kopyada `__EFMigrationsHistory` tablosunda `20261129143839_InitialCreate` kaydını doğrula. Sonra uygulamayı yalnızca bu kopyaya bağla. İkinci migration kullanıcı anahtarlarını, ilişkileri ve parola özetlerini korur. Bu senaryoda mevcut yönetici parolasıyla oturum açılır. Vize sürümünün örnek parolalarını değiştir ve kullanılmayan hesapları pasife al.

## Kod yapısı

| Bileşen | Görevi |
| --- | --- |
| `Program.cs` | MVC, Identity, çerez, bağımlılık kayıtları, SignalR ve yönlendirme |
| `Data/AppDbContext.cs` ve `Migrations/` | SQL Server, ilişkiler, benzersiz indeksler ve iki aşamalı Code First şeması |
| `Data/Identity/` | Identity'nin kullanıcı ve rol depolarını eski sayısal kullanıcı anahtarlarıyla çalıştırır |
| `Repositories/` | Genel veri erişimi ve ekrana özgü sorgular. Sayfalama, arama ve görünürlük koşulları burada uygulanır |
| `Models/ViewModels/` | Form doğrulama ve görünüm modelleri |
| `Controllers/QuestionController.cs` | Soru ve yanıt işlemleri, içerik sahipliği, oylama, bildirim |
| `Services/AnswerService.cs` | Çözüm seçimi, görünürlük ve silme işlemlerinde tutarlılık |
| `Controllers/Admin*.cs` | Yöneticinin içerik, kategori, etiket, hesap, rol ve bildirim işlemleri |
| `Hubs/AdminHub.cs` ve `wwwroot/js/admin-live.js` | Yetkili yönetim paneline SignalR üzerinden olay iletimi ve sayaç güncelleme |
| `Views/`, `wwwroot/css/` | Türkçe Razor görünümleri, Bootstrap 5.1 ve mobil düzen |

**Üyelik ve roller.** ASP.NET Core Identity, `UserManager`, `SignInManager` ve `RoleManager` kullanılır. Eski `Users` tablosundaki her üye bir sistem rolüne sahiptir. `User` ve `Admin` rolleri migration ile tanımlanır. Rol değiştirilince veya hesap kapatılınca eski oturumun güvenlik damgası geçersiz kılınır. Yönetici kendi yetkisini düşüremez ve kendi hesabını kapatamaz.

**Yayın kuralları.** Yeni ve düzenlenmiş sorular onay bekler. Yanıtı bulunan bir soruyu üye doğrudan silemez. Tek bir görünür yanıt çözüm seçilebilir. Kullanıcı kendine oy veremez. Aynı oy geri alınır, ters oy mevcut kaydı değiştirir. JavaScript isteklerinde de sahte istek önleme belirteci doğrulanır.

**Canlı panel.** Yönetici oturumu SignalR JSON protokolünü WebSocket üzerinden kullanır. `PortalChanged` ile yalnızca olay açıklaması gönderilir. Panel güncel sayıları yetki kontrollü `/Admin/Stats` isteğiyle alır. Yönetim sayfasındaki liste ve sayaçlar, bildirim sonrasında yeniden yüklenir. İstemci bağlantı kesilirse yeniden bağlanmayı dener.

## Test

Çözüm dizininde Windows ve LocalDB ile şu komutu çalıştır.

```powershell
dotnet run --project tests/PortalSmoke -c Release
```

Test uygulaması gerçek MVC istek hattını sunucu portu açmadan çalıştırır. Her çalıştırma için rastgele isimli, ayrı bir `QAPortalSmoke_...` veritabanı oluşturur. İş bitince yalnızca bu test veritabanını kaldırır. Uygulamanın kullandığı veritabanına bağlanmaz. Başarı çıktısı **OK Tüm kontroller geçti.** olur.

Testler ilk yönetici kurulumunu, üyeliği, form korumasını, yayın onayını, sahiplik kontrollerini, oy vermeyi, çözüm seçimini, filtreleri, hesap pasifleştirmeyi ve SignalR bağlantı görüşmesini kapsar. İki tarayıcıyla canlı bildirim denemesi için [sunum akışını](docs/Sunum.md) izle. GitHub Actions iş akışı Windows üzerinde Release derlemesini ve aynı LocalDB testini çalıştırmak üzere yapılandırılmıştır.

## Tasarım referansları

- [Stack Overflow – yanıtı değerlendirme](https://stackoverflow.com/help/someone-answers) örneğinden oy verme ve soru sahibinin çözüm seçmesi işlevleri alındı.
- [GitHub Discussions – topluluk konuşmaları](https://docs.github.com/en/discussions/guides/best-practices-for-community-conversations-on-github) örneği soru yazımına yardımcı metinler ve tartışma düzeni için incelendi.
- [Microsoft – özel Identity veri depoları](https://learn.microsoft.com/aspnet/core/security/authentication/identity-custom-storage-providers?view=aspnetcore-8.0) ve [SignalR yetkilendirme](https://learn.microsoft.com/aspnet/core/signalr/authn-and-authz) teknik başvuru kaynaklarıdır.
- Bootstrap ve jQuery bileşenlerinin lisansları `wwwroot/lib` altında korunur.
