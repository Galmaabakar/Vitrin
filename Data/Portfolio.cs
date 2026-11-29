using WebApplication1.Models;

namespace WebApplication1.Data
{
    // Contenu du site
    public static class Portfolio
    {
        public const string FullName = "Galma Abakar";
        public const string Role = ".NET & Web Geliştirici";
        public const string Location = "Muğla, Türkiye";
        public const string Email = "iletisim@ornek.com";
        public const string GitHubUrl = "https://github.com/Galmaabakar";
        public const string LinkedInUrl = "https://www.linkedin.com/";
        public const bool OpenToWork = true;

        public const string Tagline =
            "Arka uçta C# ile başlayıp arayüze kadar hızlı, temiz ve kullanımı keyifli web uygulamaları geliştiriyorum.";

        public static readonly string[] About =
        {
            "İlk kod satırlarımdan beri yazılım geliştirmeye tutkuyla bağlıyım. Bugün ASP.NET Core, C# ve modern ön yüz teknolojileriyle web uygulamaları geliştiriyorum.",
            "Bir ihtiyacı sade ve güvenilir bir ürüne dönüştürmeyi seviyorum: net bir mimari, okunabilir kod ve arayüz detaylarına özen."
        };

        public static readonly (string Value, string Label)[] Stats =
        {
            ("5", "tamamlanan proje")
        };

        public static readonly List<Project> Projects = new()
        {
            new()
            {
                Title = "Pricewise",
                Summary = "Geliştirme aşamasında.",
                Url = "https://github.com/Galmaabakar/pricewise",
                InProgress = true
            },
            new()
            {
                Title = "Market",
                Summary = "Geliştirme aşamasında.",
                Url = "https://github.com/Galmaabakar/Market",
                InProgress = true
            },
            new()
            {
                Title = "Projet OOP",
                Summary = "Geliştirme aşamasında.",
                Url = "https://github.com/Galmaabakar/projet-oop",
                InProgress = true
            },
            new()
            {
                Title = "Kişisel Portfolyo",
                Summary = "Şu an incelediğiniz site. ASP.NET Core Razor Pages ile geliştirildi; proje filtresi ve doğrulamalı iletişim formu içerir.",
                Tags = ["ASP.NET Core", "Razor Pages", "C#", "CSS"],
                InProgress = true
            }
        };

        public static readonly SkillGroup[] SkillGroups =
        {
            new()
            {
                Name = "Arka Uç",
                Description = "API'ler, iş mantığı ve veri.",
                Skills = ["C#", "ASP.NET Core", "Entity Framework", "SQL Server", "SQLite", "API REST"]
            },
            new()
            {
                Name = "Ön Yüz",
                Description = "Sade ve mobil uyumlu arayüzler.",
                Skills = ["HTML", "CSS", "JavaScript", "Bootstrap", "Razor Pages"]
            },
            new()
            {
                Name = "Araçlar",
                Description = "Günlük çalışma ortamım.",
                Skills = ["Git", "GitHub", "Visual Studio", "VS Code", "Docker"]
            }
        };

        public static readonly string[] ContactSubjects =
        {
            "Proje teklifi",
            "İş veya staj teklifi",
            "Soru",
            "Diğer"
        };
    }
}
