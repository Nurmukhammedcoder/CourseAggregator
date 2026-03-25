using CourseAggregator.Data;
using CourseAggregator.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseAggregator.Pages.Courses
{
    public class DetailsModel(ApplicationDbContext context) : PageModel
    {
        public Course? Course { get; set; }
        public List<Course> SimilarCourses { get; set; } = [];

        [BindProperty]
        public Review NewReview { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Course = await context.Courses
                .Include(c => c.Platform)
                .Include(c => c.Category)
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Id == Id && c.IsActive);

            if (Course == null)
                return NotFound();

            SimilarCourses = await context.Courses
                .Include(c => c.Platform)
                .Include(c => c.Category)
                .Where(c => c.Id != Id && c.IsActive &&
                    (c.CategoryId == Course.CategoryId || c.PlatformId == Course.PlatformId))
                .OrderByDescending(c => c.Rating)
                .Take(3)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Course = await context.Courses
                    .Include(c => c.Platform)
                    .Include(c => c.Category)
                    .Include(c => c.Reviews)
                    .FirstOrDefaultAsync(c => c.Id == Id);
                if (Course == null) return NotFound();

                SimilarCourses = await context.Courses
                    .Include(c => c.Platform)
                    .Include(c => c.Category)
                    .Where(c => c.Id != Id && c.IsActive &&
                        (c.CategoryId == Course.CategoryId || c.PlatformId == Course.PlatformId))
                    .OrderByDescending(c => c.Rating)
                    .Take(3)
                    .ToListAsync();

                return Page();
            }

            NewReview.CourseId = Id;
            NewReview.CreatedDate = DateTime.Now;
            context.Reviews.Add(NewReview);
            await context.SaveChangesAsync();

            var course = await context.Courses
                .Include(c => c.Reviews)
                .FirstOrDefaultAsync(c => c.Id == Id);
            if (course != null && course.Reviews.Count != 0)
            {
                course.Rating = course.Reviews.Average(r => r.Rating);
                course.ReviewsCount = course.Reviews.Count;
                await context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Спасибо за отзыв!";
            return RedirectToPage(new { Id });
        }

        public IActionResult OnPostSave()
        {
            var savedIds = HttpContext.Session.GetString("SavedCourses") ?? "";
            var ids = savedIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                              .Select(int.Parse)
                              .ToList();
            if (!ids.Contains(Id))
            {
                ids.Add(Id);
                HttpContext.Session.SetString("SavedCourses", string.Join(",", ids));
            }
            TempData["InfoMessage"] = "Курс добавлен в избранное";
            return RedirectToPage(new { Id });
        }

        // ✅ ИСПРАВЛЕННЫЙ МЕТОД
        public async Task<IActionResult> OnPostReportAsync(int id, ReportType type, string comment, string reporterName, string reporterEmail)
        {
            var course = await context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var report = new Report
            {
                CourseId = id,
                Type = type,
                Comment = comment,
                ReporterName = reporterName,
                ReporterEmail = reporterEmail,
                CreatedAt = DateTime.UtcNow,
                Status = ReportStatus.New,
                UserId = User.Identity?.Name
            };
            context.Reports.Add(report);
            await context.SaveChangesAsync();

            TempData["InfoMessage"] = "Спасибо, ваша жалоба отправлена администратору.";
            return RedirectToPage(new { id });
        }
    }
}