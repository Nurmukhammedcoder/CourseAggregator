using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CourseAggregator.Models;

namespace CourseAggregator.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Platform> Platforms => Set<Platform>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Review> Reviews => Set<Review>();

        // Новые модули
        public DbSet<DuplicateGroup> DuplicateGroups => Set<DuplicateGroup>();
        public DbSet<CourseDuplicate> CourseDuplicates => Set<CourseDuplicate>();
        public DbSet<Report> Reports => Set<Report>();
        public DbSet<MediaFile> MediaFiles => Set<MediaFile>(); // переименовано
        public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Course>()
                .HasOne(c => c.Platform)
                .WithMany(p => p.Courses)
                .HasForeignKey(c => c.PlatformId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Course>()
                .HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Course>()
                .HasMany(c => c.Reviews)
                .WithOne(r => r.Course)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Duplicates
            builder.Entity<CourseDuplicate>()
                .HasOne(cd => cd.Course)
                .WithMany()
                .HasForeignKey(cd => cd.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CourseDuplicate>()
                .HasOne(cd => cd.DuplicateGroup)
                .WithMany(dg => dg.CourseDuplicates)
                .HasForeignKey(cd => cd.DuplicateGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // Reports
            builder.Entity<Report>()
                .HasOne(r => r.Course)
                .WithMany()
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserSubscriptions
            builder.Entity<UserSubscription>()
                .HasOne(us => us.User)
                .WithMany()
                .HasForeignKey(us => us.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserSubscription>()
                .HasOne(us => us.Category)
                .WithMany()
                .HasForeignKey(us => us.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Индексы
            builder.Entity<DuplicateGroup>()
                .HasIndex(dg => dg.IsResolved);

            builder.Entity<Report>()
                .HasIndex(r => r.Status);
            // Seed данные
            builder.Entity<Platform>().HasData(
                new Platform { Id = 1, Name = "Coursera", Website = "https://www.coursera.org" },
                new Platform { Id = 2, Name = "Udemy", Website = "https://www.udemy.com" },
                new Platform { Id = 3, Name = "Stepik", Website = "https://stepik.org" },
                new Platform { Id = 4, Name = "Яндекс.Практикум", Website = "https://practicum.yandex.ru" },
                new Platform { Id = 5, Name = "Skillbox", Website = "https://skillbox.ru" },
                new Platform { Id = 6, Name = "Нетология", Website = "https://netology.ru" }
            );

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Программирование", IconClass = "bi-code-slash" },
                new Category { Id = 2, Name = "Дизайн", IconClass = "bi-palette" },
                new Category { Id = 3, Name = "Маркетинг", IconClass = "bi-megaphone" },
                new Category { Id = 4, Name = "Анализ данных", IconClass = "bi-bar-chart" },
                new Category { Id = 5, Name = "Бизнес", IconClass = "bi-briefcase" },
                new Category { Id = 6, Name = "Иностранные языки", IconClass = "bi-translate" },
                new Category { Id = 7, Name = "Личностный рост", IconClass = "bi-person-badge" }
            );

            builder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Title = "C# для начинающих",
                    Description = "Освойте C# с нуля и научитесь создавать приложения",
                    Url = "https://www.coursera.org/learn/c-sharp",
                    ImageUrl = "https://img-c.udemycdn.com/course/240x135/1074316_1df9_2.jpg",
                    Price = 4900,
                    PlatformId = 1,
                    CategoryId = 1,
                    Language = "Русский",
                    DurationHours = 40,
                    Difficulty = DifficultyLevel.Beginner,
                    Rating = 4.7,
                    ReviewsCount = 1243,
                    PublishedDate = new DateTime(2023, 1, 15),
                    IsActive = true
                },
                new Course
                {
                    Id = 2,
                    Title = "Веб-разработка на ASP.NET Core",
                    Description = "Создавайте современные веб-приложения с ASP.NET Core",
                    Url = "https://www.udemy.com/course/aspnet-core-web-development",
                    ImageUrl = "https://img-c.udemycdn.com/course/240x135/1565838_e54e_16.jpg",
                    Price = 12990,
                    PlatformId = 2,
                    CategoryId = 1,
                    Language = "Русский",
                    DurationHours = 56,
                    Difficulty = DifficultyLevel.Intermediate,
                    Rating = 4.8,
                    ReviewsCount = 892,
                    PublishedDate = new DateTime(2023, 3, 10),
                    IsActive = true
                },
                new Course
                {
                    Id = 3,
                    Title = "Python для анализа данных",
                    Description = "Анализируйте данные с помощью pandas, numpy и matplotlib",
                    Url = "https://stepik.org/course/524/promo",
                    ImageUrl = "https://img-c.udemycdn.com/course/240x135/1754098_e0df_3.jpg",
                    Price = 0,
                    PlatformId = 3,
                    CategoryId = 4,
                    Language = "Русский",
                    DurationHours = 32,
                    Difficulty = DifficultyLevel.Intermediate,
                    Rating = 4.6,
                    ReviewsCount = 2145,
                    PublishedDate = new DateTime(2023, 2, 1),
                    IsActive = true
                },
                new Course
                {
                    Id = 4,
                    Title = "Дизайн интерфейсов",
                    Description = "UX/UI дизайн с нуля до профи",
                    Url = "https://practicum.yandex.ru/ux-ui-designer",
                    ImageUrl = "https://img-c.udemycdn.com/course/240x135/1650610_9a6e_2.jpg",
                    Price = 78900,
                    PlatformId = 4,
                    CategoryId = 2,
                    Language = "Русский",
                    DurationHours = 320,
                    Difficulty = DifficultyLevel.Beginner,
                    Rating = 4.9,
                    ReviewsCount = 567,
                    PublishedDate = new DateTime(2023, 4, 5),
                    IsActive = true
                },
                new Course
                {
                    Id = 5,
                    Title = "SQL для начинающих",
                    Description = "Изучите SQL с нуля и научитесь работать с базами данных",
                    Url = "https://stepik.org/course/123",
                    ImageUrl = "https://img-c.udemycdn.com/course/240x135/1951654_6e6e.jpg",
                    Price = 0,
                    PlatformId = 3,
                    CategoryId = 4,
                    Language = "Русский",
                    DurationHours = 20,
                    Difficulty = DifficultyLevel.Beginner,
                    Rating = 4.5,
                    ReviewsCount = 890,
                    PublishedDate = new DateTime(2023, 6, 10),
                    IsActive = true
                },
                new Course
                {
                    Id = 6,
                    Title = "Маркетинг в социальных сетях",
                    Description = "Продвижение в Instagram, VK, Telegram",
                    Url = "https://netology.ru/programs/smm",
                    ImageUrl = "https://img-c.udemycdn.com/course/240x135/2012932_8d1f.jpg",
                    Price = 45000,
                    PlatformId = 6,
                    CategoryId = 3,
                    Language = "Русский",
                    DurationHours = 120,
                    Difficulty = DifficultyLevel.Intermediate,
                    Rating = 4.7,
                    ReviewsCount = 321,
                    PublishedDate = new DateTime(2023, 7, 22),
                    IsActive = true
                }
            );
        }
    }
}