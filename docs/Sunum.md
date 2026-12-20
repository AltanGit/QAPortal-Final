# Sunum provası ve yönerge kontrolü

## İki pencereyle canlı deneme

Önce normal tarayıcıda yönetici kurulumunu tamamla. Gizli pencerede ayrı bir üye hesabı aç. İki pencereyi yan yana getir. Parolaları ve kişisel e-posta adreslerini kayıt sırasında gösterme.

| Süre | Ekranda yapılacak işlem | Anlatımın ana fikri |
| --- | --- | --- |
| 00.00–00.30 | Ana sayfada bir etiket seç, arama yap, Yanıtsız filtresini aç. | Genel arayüz yalnızca onaylı ve görünür soruları listeler. |
| 00.30–01.10 | Yönetici panelini Genel bakış ekranında bırak. Üye hesabında Soru sor ile bir başlık, açıklama, kategori ve iki etiket gönder. | Sahip bilgisi kullanıcı oturumundan alınır. Yeni soru onay bekler. |
| 01.10–01.50 | Yönetim ekranında Canlı durumunu, değişen sayacı ve son soruyu göster. Sorular bölümünden onay ver. | SignalR olayı sunucudan gelir. Liste ve sayaçlar yenilenir. Onay işlemi AJAX kullanır. |
| 01.50–02.35 | Yönetici hesabıyla genel sayfada yanıt yaz. Üye penceresinde soruyu tekrar aç, yanıta oy ver ve çözüm seç. | Oy için sayfa yenilenmez. Aynı soruda iki kabul edilmiş yanıt bulunamaz. |
| 02.35–03.05 | Üyeden bir içerik bildirimi gönder. Yönetici ekranında gerekçeyi incele. Kullanıcılar sayfasında rol seçiciyi göster. | Yönetici dışındaki kullanıcılar panele ve yönetim kanalına erişemez. Rol değişimi eski oturumu kapatır. |
| 03.05–03.50 | Visual Studio'da Program.cs, AppDbContext ve Migrations dizinlerini aç. | Identity kullanıcı ve rol depolarına bağlanır. SQL Server şemasını Code First migration dosyaları oluşturur. |
| 03.50–04.35 | PortalRepository, AnswerService, AdminHub ve admin-live.js içinden ilgili metotları göster. | Sorgu, çözüm seçimi ve gerçek zamanlı iletim ayrı sorumluluklardır. |
| 04.35–04.45 | Test çıktısı ve GitHub deposu ile bitir. | Yayın, erişim ve sahiplik kontrolleri ayrı oturumlarla sınanır. |

**Örnek soru** — ASP.NET Core ile yönetim sayfasındaki sayaçlar nasıl güncellenir?

**Açıklama** — Yeni bir soru kaydedildiğinde yönetici sayfayı yenilemeden bekleyen soru sayısını görsün istiyorum. Hangi bileşenleri kullanmalıyım?

**Örnek yanıt** — Yönetim panelini yetkili bir SignalR Hub'ına bağla. Kayıt tamamlandığında bir olay gönder. Tarayıcı bu olayı alınca sayaçları yetkili bir HTTP isteğiyle güncellesin.

## Yönergeyi kontrol et

| Beklenti | Projedeki karşılığı |
| --- | --- |
| Son rakamı 1 olan öğrencinin konusu | Soru–Cevap Portalı. Kendi numaranın son hanesini doğrula. |
| Visual Studio 2022 ve .NET 7 veya üstü MVC | QAPortal.sln, net8.0, ASP.NET Core MVC |
| Genel ve yönetici arayüzleri, Bootstrap 4 veya üstü | İki ayrı Razor düzeni ve yerel Bootstrap 5.1 |
| SQL Server ve Code First | AppDbContext, InitialCreate ve PortalIdentity migration dosyaları |
| Model, ViewModel, Repository | Models/Entities, Models/ViewModels, Repositories/Abstract ve Concrete |
| Çerezle giriş, Identity ve roller | AccountController, PortalUserStore, PortalRoleStore, AdminUserController |
| Yönetici sayfaları | Kategori, etiket, soru, yanıt, kullanıcı, rol ve bildirim yönetimi |
| AJAX | İçerik arama, yayın onayı, oy verme, rol değiştirme |
| Kullanıcı ekranları | Arama, filtre, soru, yanıt, oy, çözüm, profil, parola, bildirim |
| Yönetim panelinde SignalR | AdminHub, AdminEventFilter, admin-live.js ve Admin/Stats |
| GitHub güncellemesi ve YouTube videosu | Dış hesaplarda tamamlanacak. Teslim rehberini izle. |
| Final günü | Bağlantıları forma ekle ve okulun ilan ettiği tarihte sınava katıl. |

## Teknik sorular

**Neden UserManager ve SignInManager ayrı?** Biri kullanıcı ve parola yönetimini, diğeri oturum açmayı ve çerezleri üstlenir. Kullanıcı tablosunu korumak için Identity'nin veri deposu arayüzleri uygulandı.

**Neden hem AJAX hem SignalR var?** AJAX ile tarayıcı bir işlem başlatır. SignalR ile yönetici bir başka kullanıcının yaptığı işlemden anında haberdar olur. Olayın ardından güncel veriyi yine yönetici yetkisi gerektiren uç nokta sağlar.

**Çözüm seçimi nasıl korunuyor?** Sahiplik sunucuda kontrol edilir. Önceki çözüm ve yeni çözüm aynı transaction içinde güncellenir. SQL Server'daki filtreli benzersiz indeks ikinci bir kabul edilmiş cevaba izin vermez.

**Giriş sonrası eski rol neden korunmuyor?** Rol veya hesap durumu değişince güvenlik damgası yenilenir. Sonraki istekte eski çerez doğrulamadan geçmez.
