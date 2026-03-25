using CourseAggregator.Data;
using CourseAggregator.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseAggregator.Pages
{
    public class IndexModel(ApplicationDbContext context, ILogger<IndexModel> logger) : PageModel
    {
        public List<Course> FeaturedCourses { get; set; } = [];
        public List<Course> FreeCourses { get; set; } = [];
        public List<Course> NewCourses { get; set; } = [];
        public Dictionary<string, int> CategoryStats { get; set; } = [];

        public async Task OnGetAsync()
        {
            try
            {
                // Рекомендуемые (рейтинг >= 4.5)
                FeaturedCourses = await context.Courses
                    .Include(c => c.Platform)
                    .Include(c => c.Category)
                    .Where(c => c.IsActive && c.Rating >= 4.5)
                    .OrderByDescending(c => c.Rating)
                    .Take(6)
                    .ToListAsync();

                // Бесплатные
                FreeCourses = await context.Courses
                    .Include(c => c.Platform)
                    .Include(c => c.Category)
                    .Where(c => c.IsActive && c.Price == 0)
                    .OrderByDescending(c => c.PublishedDate)
                    .Take(4)
                    .ToListAsync();

                // Новые
                NewCourses = await context.Courses
                    .Include(c => c.Platform)
                    .Include(c => c.Category)
                    .Where(c => c.IsActive)
                    .OrderByDescending(c => c.PublishedDate)
                    .Take(4)
                    .ToListAsync();

                // Статистика категорий
                var categories = await context.Categories
                    .Include(c => c.Courses)
                    .ToListAsync();
                CategoryStats = categories.ToDictionary(c => c.Name, c => c.Courses.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка загрузки главной страницы");
            }
        }
    }
}