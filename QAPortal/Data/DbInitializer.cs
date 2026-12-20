// Dosya: Data/DbInitializer.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QAPortal.Models.Entities;

namespace QAPortal.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Bekleyen migration varsa otomatik uygula
            await context.Database.MigrateAsync();

            // Veritabanı zaten doluysa tekrar ekleme yapma
            if (await context.Users.AnyAsync())
            {
                return;
            }

            var manager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var settings = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var env = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
            var secret = settings["Bootstrap:AdminPassword"];
            if (!env.IsDevelopment() && string.IsNullOrEmpty(secret))
                throw new InvalidOperationException("İlk kurulum için Bootstrap__AdminPassword tanımlayın.");
            await using var transaction = await context.Database.BeginTransactionAsync();

            // 1. Kullanıcılar
            var admin = new AppUser
            {
                FullName = "Sistem Yöneticisi",
                UserName = "admin",
                Email = "admin@qaportal.com",
                Role = "Admin",
                Bio = "Soru-Cevap Portalı Baş Yöneticisi ve .NET Mimarı.",
                ReputationScore = 1500,
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-60)
            };


            var user1 = new AppUser
            {
                FullName = "Ahmet Yılmaz",
                UserName = "ahmetdev",
                Email = "ahmet@qaportal.com",
                Role = "User",
                Bio = "Backend geliştirici, C# ve SQL Server tutkunu.",
                ReputationScore = 420,
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-45)
            };


            var user2 = new AppUser
            {
                FullName = "Zeynep Kaya",
                UserName = "zeynepk",
                Email = "zeynep@qaportal.com",
                Role = "User",
                Bio = "Full-Stack geliştirici, React ve ASP.NET Core üzerine çalışıyorum.",
                ReputationScore = 680,
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-30)
            };


            var user3 = new AppUser
            {
                FullName = "Mehmet Demir",
                UserName = "mdemir",
                Email = "mehmet@qaportal.com",
                Role = "User",
                Bio = "Bilgisayar Programcılığı öğrencisi, Python ve veritabanı öğreniyorum.",
                ReputationScore = 150,
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-15)
            };


            var created = string.IsNullOrEmpty(secret)
                ? await manager.CreateAsync(admin)
                : await manager.CreateAsync(admin, secret);
            if (!created.Succeeded) throw new InvalidOperationException(string.Join(" ", created.Errors.Select(x => x.Description)));
            foreach (var author in new[] { user1, user2, user3 })
            {
                // Örnek yazarların oturum açabileceği ortak bir parola bulunmaz.
                if (!(await manager.CreateAsync(author)).Succeeded)
                    throw new InvalidOperationException("Örnek üye eklenemedi.");
            }

            // 2. Kategoriler
            var catCsharp = new Category
            {
                Name = "C# & .NET",
                Slug = "csharp-dotnet",
                Description = "C# dili, LINQ, OOP ve .NET ekosistemi üzerine teknik sorular.",
                IconClass = "bi bi-code-slash",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-55)
            };

            var catAspNet = new Category
            {
                Name = "ASP.NET Core MVC",
                Slug = "aspnet-core-mvc",
                Description = "MVC mimarisi, Middleware, Identity, SignalR ve Web API konuları.",
                IconClass = "bi bi-globe2",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-55)
            };

            var catSql = new Category
            {
                Name = "SQL Server & EF Core",
                Slug = "sql-server-ef-core",
                Description = "Veritabanı tasarımı, T-SQL sorguları, Code-First ve Migration hataları.",
                IconClass = "bi bi-database",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-55)
            };

            var catFrontend = new Category
            {
                Name = "JavaScript & Frontend",
                Slug = "javascript-frontend",
                Description = "HTML5, CSS3, Bootstrap 5, jQuery, AJAX ve modern JavaScript çözümleri.",
                IconClass = "bi bi-braces",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-55)
            };

            var catPython = new Category
            {
                Name = "Python & Yapay Zeka",
                Slug = "python-yapay-zeka",
                Description = "Python programlama, görüntü işleme, OpenCV ve veri bilimi.",
                IconClass = "bi bi-cpu",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-55)
            };

            var catGit = new Category
            {
                Name = "Git & DevOps",
                Slug = "git-devops",
                Description = "GitHub sürüm kontrolü, CI/CD süreçleri ve sunucu yayınlama.",
                IconClass = "bi bi-git",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-55)
            };

            context.Categories.AddRange(catCsharp, catAspNet, catSql, catFrontend, catPython, catGit);
            await context.SaveChangesAsync();

            // 3. Etiketler
            var tagCsharp = new Tag { Name = "csharp", Slug = "csharp", Description = "C# programlama dili" };
            var tagAspNet = new Tag { Name = "aspnet-core", Slug = "aspnet-core", Description = "ASP.NET Core web çatısı" };
            var tagEfCore = new Tag { Name = "ef-core", Slug = "ef-core", Description = "Entity Framework Core ORM" };
            var tagSql = new Tag { Name = "sql-server", Slug = "sql-server", Description = "Microsoft SQL Server" };
            var tagBootstrap = new Tag { Name = "bootstrap-5", Slug = "bootstrap-5", Description = "Bootstrap 5 CSS kütüphanesi" };
            var tagAjax = new Tag { Name = "ajax", Slug = "ajax", Description = "Asenkron istemci-sunucu veri alışverişi" };
            var tagLinq = new Tag { Name = "linq", Slug = "linq", Description = "Language Integrated Query" };
            var tagAuth = new Tag { Name = "cookie-auth", Slug = "cookie-auth", Description = "Çerez tabanlı kimlik doğrulama" };
            var tagPython = new Tag { Name = "python", Slug = "python", Description = "Python programlama dili" };
            var tagGit = new Tag { Name = "github", Slug = "github", Description = "Git ve GitHub yönetimi" };

            context.Tags.AddRange(tagCsharp, tagAspNet, tagEfCore, tagSql, tagBootstrap, tagAjax, tagLinq, tagAuth, tagPython, tagGit);
            await context.SaveChangesAsync();

            // 4. Sorular (Bazıları onaylı, bazıları admin onayı bekliyor)
            var q1 = new Question
            {
                Title = "EF Core Code-First kullanırken 'multiple cascade paths' hatası nasıl çözülür?",
                Slug = "ef-core-multiple-cascade-paths-hatasi-nasil-cozulur",
                Content = "SQL Server üzerinde Update-Database çalıştırdığımda Vote ve Report tablolarında 'may cause cycles or multiple cascade paths' hatası alıyorum. Fluent API ile hangi ilişkileri Restrict yapmalıyım?",
                ViewCount = 342,
                IsSolved = true,
                IsApproved = true,
                IsActive = true,
                UserId = user1.Id,
                CategoryId = catSql.Id,
                CreatedAt = DateTime.Now.AddDays(-12)
            };

            var q2 = new Question
            {
                Title = "ASP.NET Core MVC projesinde Repository Pattern neden tercih edilir?",
                Slug = "aspnet-core-mvc-repository-pattern-neden-tercih-edilir",
                Content = "Controller içinde doğrudan AppDbContext çağırmak yerine IGenericRepository<T> ve özelleştirilmiş Repository sınıfları yazmanın gerçek projelerdeki somut avantajları nelerdir?",
                ViewCount = 215,
                IsSolved = true,
                IsApproved = true,
                IsActive = true,
                UserId = user3.Id,
                CategoryId = catAspNet.Id,
                CreatedAt = DateTime.Now.AddDays(-9)
            };

            var q3 = new Question
            {
                Title = "Bootstrap 5 Modal içinden Fetch API ile AJAX POST gönderirken AntiForgeryToken nasıl eklenir?",
                Slug = "bootstrap-5-modal-ajax-post-antiforgerytoken",
                Content = "Sayfa yenilenmeden kategori ekleme formu yaptım fakat Controller üzerinde [ValidateAntiForgeryToken] aktifken 400 Bad Request dönüyor. Token değerini header ile nasıl göndermeliyim?",
                ViewCount = 178,
                IsSolved = false,
                IsApproved = true,
                IsActive = true,
                UserId = user2.Id,
                CategoryId = catFrontend.Id,
                CreatedAt = DateTime.Now.AddDays(-5)
            };

            var q4 = new Question
            {
                Title = "ASP.NET Core Cookie Authentication'da oturum süresini (SlidingExpiration) nasıl ayarlarım?",
                Slug = "aspnet-core-cookie-authentication-sliding-expiration",
                Content = "Kullanıcı admin panelinde aktif işlem yaparken oturumunun 30 dakika dolmadan uzamasını istiyorum. Program.cs içinde AddCookie ayarları nasıl yapılmalı?",
                ViewCount = 124,
                IsSolved = true,
                IsApproved = true,
                IsActive = true,
                UserId = user1.Id,
                CategoryId = catAspNet.Id,
                CreatedAt = DateTime.Now.AddDays(-3)
            };

            var q5 = new Question
            {
                Title = "LINQ sorgularında Include ve AsNoTracking kullanımı performansı ne kadar etkiler?",
                Slug = "linq-include-asnotracking-performans-etkisi",
                Content = "Sadece listeleme yapılan sayfalarda AsNoTracking() kullanmak RAM tüketimini azaltır mı? İlişkili tabloları çekerken dikkat edilmesi gereken noktalar neler?",
                ViewCount = 46,
                IsSolved = false,
                IsApproved = true,
                IsActive = true,
                UserId = user3.Id,
                CategoryId = catCsharp.Id,
                CreatedAt = DateTime.Now.AddDays(-1)
            };

            var q6 = new Question
            {
                Title = "Visual Studio projesini GitHub'a yüklerken bin ve obj klasörleri nasıl hariç tutulur?",
                Slug = "visual-studio-github-bin-obj-gitignore",
                Content = "Projemin boyutunu şişirmeden sadece kaynak kodları GitHub'a göndermek istiyorum. .NET 8 için en temiz .gitignore dosyası nasıl oluşturulur?",
                ViewCount = 19,
                IsSolved = false,
                IsApproved = false,
                IsActive = true,
                UserId = user2.Id,
                CategoryId = catGit.Id,
                CreatedAt = DateTime.Now.AddHours(-6)
            };

            context.Questions.AddRange(q1, q2, q3, q4, q5, q6);
            await context.SaveChangesAsync();

            // 5. Soru-Etiket İlişkileri
            var questionTags = new List<QuestionTag>
            {
                new QuestionTag { QuestionId = q1.Id, TagId = tagEfCore.Id },
                new QuestionTag { QuestionId = q1.Id, TagId = tagSql.Id },
                new QuestionTag { QuestionId = q2.Id, TagId = tagAspNet.Id },
                new QuestionTag { QuestionId = q2.Id, TagId = tagCsharp.Id },
                new QuestionTag { QuestionId = q3.Id, TagId = tagBootstrap.Id },
                new QuestionTag { QuestionId = q3.Id, TagId = tagAjax.Id },
                new QuestionTag { QuestionId = q4.Id, TagId = tagAspNet.Id },
                new QuestionTag { QuestionId = q4.Id, TagId = tagAuth.Id },
                new QuestionTag { QuestionId = q5.Id, TagId = tagLinq.Id },
                new QuestionTag { QuestionId = q5.Id, TagId = tagEfCore.Id },
                new QuestionTag { QuestionId = q6.Id, TagId = tagGit.Id }
            };
            context.QuestionTags.AddRange(questionTags);
            await context.SaveChangesAsync();

            // 6. Cevaplar
            var a1 = new Answer
            {
                Content = "OnModelCreating içinde aynı tabloya birden fazla yoldan ulaşan yabancı anahtarları .OnDelete(DeleteBehavior.Restrict) olarak işaretlemelisin. Özellikle User -> Answer ve Vote/Report üzerindeki tüm FK'ları Restrict yapmak sorunu kökten çözer.",
                IsAccepted = true,
                IsActive = true,
                QuestionId = q1.Id,
                UserId = user2.Id,
                CreatedAt = DateTime.Now.AddDays(-11)
            };

            var a2 = new Answer
            {
                Content = "Alternatif olarak silme işlemlerinde veriyi fiziksel silmek yerine IsActive = false (Soft Delete) yaklaşımını kullanırsan cascade karmaşasına hiç girmezsin.",
                IsAccepted = false,
                IsActive = true,
                QuestionId = q1.Id,
                UserId = admin.Id,
                CreatedAt = DateTime.Now.AddDays(-11).AddHours(3)
            };

            var a3 = new Answer
            {
                Content = "Repository Pattern, veri erişim katmanını iş mantığından (Controller/Service) izole eder. Kod tekrarını önler, birim test (Unit Test) yazmayı kolaylaştırır ve ileride veritabanı veya ORM değiştiğinde Controller kodlarına dokunmanı engeller.",
                IsAccepted = true,
                IsActive = true,
                QuestionId = q2.Id,
                UserId = admin.Id,
                CreatedAt = DateTime.Now.AddDays(-8)
            };

            var a4 = new Answer
            {
                Content = "Sayfada @Html.AntiForgeryToken() üretip JavaScript tarafında document.querySelector('input[name=\"__RequestVerificationToken\"]').value değerini Fetch header'ına 'RequestVerificationToken' anahtarıyla eklersen 400 hatası düzelir.",
                IsAccepted = false,
                IsActive = true,
                QuestionId = q3.Id,
                UserId = user1.Id,
                CreatedAt = DateTime.Now.AddDays(-4)
            };

            var a5 = new Answer
            {
                Content = "Identity kullanıyorsan Program.cs içinde ConfigureApplicationCookie ayarlarına options.ExpireTimeSpan = TimeSpan.FromMinutes(30); ve options.SlidingExpiration = true; satırlarını eklemen yeterli. Böylece geçerlilik süresinin yarısından sonra gelen istekte çerez yenilenir.",
                IsAccepted = true,
                IsActive = true,
                QuestionId = q4.Id,
                UserId = user2.Id,
                CreatedAt = DateTime.Now.AddDays(-2)
            };

            context.Answers.AddRange(a1, a2, a3, a4, a5);
            await context.SaveChangesAsync();

            // 7. Oylar
            var votes = new List<Vote>
            {
                new Vote { Value = 1, UserId = user2.Id, QuestionId = q1.Id },
                new Vote { Value = 1, UserId = user3.Id, QuestionId = q1.Id },
                new Vote { Value = 1, UserId = user1.Id, AnswerId = a1.Id },
                new Vote { Value = 1, UserId = admin.Id, AnswerId = a1.Id },
                new Vote { Value = 1, UserId = user1.Id, QuestionId = q2.Id },
                new Vote { Value = 1, UserId = user2.Id, AnswerId = a3.Id }
            };
            context.Votes.AddRange(votes);
            await context.SaveChangesAsync();

            // 8. Moderasyon Şikayetleri
            var reports = new List<Report>
            {
                new Report
                {
                    Reason = "Sorunun başlığı ile kategorisi tam eşleşmiyor, incelenebilir.",
                    Status = "Pending",
                    ReporterUserId = user1.Id,
                    QuestionId = q5.Id,
                    CreatedAt = DateTime.Now.AddHours(-10)
                },
                new Report
                {
                    Reason = "Cevapta örnek kod bloğu eksik kalmış.",
                    Status = "Reviewed",
                    AdminNote = "Cevap teknik olarak yeterli görüldü.",
                    ReporterUserId = user3.Id,
                    AnswerId = a4.Id,
                    CreatedAt = DateTime.Now.AddDays(-2)
                }
            };
            context.Reports.AddRange(reports);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
    }
}
