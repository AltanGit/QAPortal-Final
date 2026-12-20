# Finali mevcut GitHub deposuna yükleme

Yerel vize projesinin kayıtlı uzak adresi [AltanGit/QAPortal-MVC](https://github.com/AltanGit/QAPortal-MVC), dalı `main`. Bu rehber vize geçmişini koruyarak finali aynı depoya ekler. Aşağıdaki iki yöntemden yalnızca birini uygula.

## 1. Visual Studio 2022 ile ilerle

1. ZIP'i çıkar. İçinde `QAPortal.sln`, `QAPortal`, `tests`, `docs`, `.github`, `.gitignore` ve `README.md` bulunan dizin finalin kök klasörüdür. Önce buradaki kopyayı çalıştır. Admin parolanı belirle ve gizli pencerede bir üye kaydet.
2. Visual Studio'da **Git → Depoyu Klonla** menüsünü aç. Adrese `https://github.com/AltanGit/QAPortal-MVC.git` yapıştır. Yerel hedef olarak yeni, boş bir dizin seç. Mevcut vize klasörün korunur. Gerekirse GitHub hesabınla tarayıcıda oturum aç.
3. Klonlanan dizinde dalın `main` olduğunu doğrula. **Git → Yeni Dal** ile `final` dalını oluştur ve bu dala geç. Visual Studio'yu kapat.
4. Dosya Gezgini'nde gizli öğeleri göster. Çıkardığın final klasöründeki dosyaların **içeriğini** klonun köküne kopyala. İki çözüm dosyası aynı konumda buluşmalı. Aynı adlı kaynak dosyalarını güncelle. `.git` klasörüne dokunma. ZIP'i veya MP4'ü deponun içine bırakma.
5. Kopyalama sonunda vizeden kalan şu dört eski dosya yeni pakette yoktur. Yalnızca yeni klonda hâlâ bulunuyorsa kaldır. Bunlar `QAPortal/Views/Home/Privacy.cshtml`, `QAPortal/Views/Shared/_Layout.cshtml.css`, `QAPortal/Views/Shared/_AdminLayout.cshtml.cs` ve `QAPortal/wwwroot/favicon.ico` dosyalarıdır.
6. Klondaki `QAPortal.sln` dosyasını aç. **Derle → Çözümü Yeniden Derle** seçeneğini kullan. Terminalde çözümün bulunduğu klasörden `dotnet run --project tests/PortalSmoke -c Release` komutunu çalıştır. Son satırda tüm kontrollerin geçtiğini gör.
7. **Görünüm → Git Değişiklikleri** ekranında dosyaları incele. `.github/workflows/build.yml`, `tests`, `docs`, `Migrations` ve `wwwroot` listede bulunmalı. `.vs`, `bin`, `obj`, kullanıcı ayarları, parola, veritabanı dosyası veya video bulunmamalı. Mesaj olarak **Final için üyelik, soru-cevap akışı ve canlı yönetim paneli eklendi** yaz. Önce **Tümünü işle**, ardından **Gönder / Push** seçeneğini kullan.
8. GitHub'da [depoyu aç](https://github.com/AltanGit/QAPortal-MVC). **Compare & pull request** üzerinden hedef dalı `main`, kaynak dalı `final` seç. **Create pull request** ile aç. **Actions** ve değişen dosyaları kontrol et. Başarılı sonuçtan sonra **Merge pull request → Confirm merge** ile birleştir.
9. `main` dalında README, iki migration, kullanıcı ekranları ve test projesi görünmeli. Formda tek bir dosyanın veya karşılaştırma ekranının bağlantısı yerine depo adresini kullan.

## 2. Terminali tercih edersen

PowerShell'i, final ZIP'inden çıkan ve `QAPortal.sln` bulunan klasörde aç. Klonlama hedefi olarak bir üst dizinde yeni `QAPortal-GitHub` kullanılır. Her komutu tek tek çalıştır. Hata alırsan sonraki komuta geçme.

```powershell
git clone https://github.com/AltanGit/QAPortal-MVC.git ..\QAPortal-GitHub
Set-Location ..\QAPortal-GitHub
git switch main
git switch -c final
git remote -v
```

Yukarıdaki 4 ve 5. adımlardaki dosya kopyalamasını yap. Sonra şu komutlarla devam et.

```powershell
dotnet build QAPortal.sln -c Release
dotnet run --project tests/PortalSmoke -c Release
git status --short
git add -- QAPortal.sln QAPortal tests docs .github .gitignore README.md
git diff --cached --stat
git diff --cached --check
git commit -m "Final için üyelik, soru-cevap akışı ve canlı yönetim paneli eklendi"
git push -u origin final
```

Tarayıcıdan 8 ve 9. adımları tamamla. Depoda `final` dalı daha önce kullanılmışsa yeni bir dal adı seç. Zorla gönderme yapma.

## YouTube ve sınav formu

1. Tanıtım videosunu baştan sona izle. Türkçe sentetik ses kullanıldı. Kod ve sistem akışı anlatılır. Dilersen [sunum notları](Sunum.md) ile kendi sesini ve uygulama kaydını hazırlayabilirsin. Video **5 dakikayı geçmemeli**.
2. [YouTube Studio](https://studio.youtube.com/) üzerinde **Oluştur → Video yükle** adımlarını izle. Örnek başlık **QAPortal | İnternet Programcılığı I Final Projesi | Altan Duran** olabilir. Açıklamaya GitHub depo bağlantısını ekle. Hedef kitle sorusunu videona uygun şekilde yanıtla.
3. Bağlantıyla izlenebilmesi için **Liste dışı** görünürlüğü kullanılabilir. Gizli videoya ve özel depoya erişimi olmayan değerlendirici içeriği göremez. GitHub ve YouTube bağlantılarını oturum kapalı bir pencerede dene. Özel depoyu herkese açmadan önce içerik ve paylaşım tercihini kontrol et.
4. Dersin formu açıldığında GitHub depo adresi ile YouTube izleme bağlantısını ayrı alanlara yapıştır. Gönderimin kabul edildiğini doğrula.
5. Yönergeye göre okulun belirlediği final tarihinde sınava katılmak da gerekiyor. Bağlantı göndermek katılımın yerini tutmuyor.
