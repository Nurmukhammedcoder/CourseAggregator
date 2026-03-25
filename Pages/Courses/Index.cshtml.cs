using CourseAggregator.Data;
using CourseAggregator.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseAggregator.Pages.Courses
{
    public class IndexModel(ApplicationDbContext context) : PageModel
    {
        public List<Course> Courses { get; set; } = [];
        public List<Platform> Platforms { get; set; } = [];
        public List<Category> Categories { get; set; } = [];

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? PlatformId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DifficultyLevel? Difficulty { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Language { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool? FreeOnly { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortBy { get; set; }

        public async Task OnGetAsync()
        {
            IQueryable<Course> query = context.Courses
                .Include(c => c.Platform)
                .Include(c => c.Category)
                .Where(c => c.IsActive);

            // Фильтр по поиску (регистронезависимый)
            if (!string.IsNullOrEmpty(Search))
            {
                var searchLower = Search.ToLower();
                query = query.Where(c => c.Title.ToLower().Contains(searchLower) ||
                    (c.Description != null && c.Description.ToLower().Contains(searchLower)));
            }

            if (PlatformId.HasValue)
                query = query.Where(c => c.PlatformId == PlatformId.Value);

            if (CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == CategoryId.Value);

            if (Difficulty.HasValue)
                query = query.Where(c => c.Difficulty == Difficulty.Value);

            if (!string.IsNullOrEmpty(Language))
                query = query.Where(c => c.Language == Language);

            if (FreeOnly == true)
                query = query.Where(c => c.Price == 0);

            // Сортировка
            query = SortBy switch
            {
                "price_asc" => query.OrderBy(c => c.Price),
                "price_desc" => query.OrderByDescending(c => c.Price),
                "rating" => query.OrderByDescending(c => c.Rating),
                "newest" => query.OrderByDescending(c => c.PublishedDate),
                "duration" => query.OrderBy(c => c.DurationHours),
                _ => query.OrderByDescending(c => c.Rating)
            };

            Courses = await query.ToListAsync();
            Platforms = await context.Platforms.ToListAsync();
            Categories = await context.Categories.ToListAsync();
        }
    }
}