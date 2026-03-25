using CourseAggregator.Data;
using CourseAggregator.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseAggregator.Pages
{
    public class SavedModel(ApplicationDbContext context) : PageModel
    {
        public List<Course> SavedCourses { get; set; } = [];

        public async Task OnGetAsync()
        {
            var savedIdsString = HttpContext.Session.GetString("SavedCourses");
            if (string.IsNullOrEmpty(savedIdsString))
            {
                SavedCourses = [];
                return;
            }

            var ids = savedIdsString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToList();
            SavedCourses = await context.Courses
                .Include(c => c.Platform)
                .Include(c => c.Category)
                .Where(c => ids.Contains(c.Id) && c.IsActive)
                .ToListAsync();
        }
    }
}