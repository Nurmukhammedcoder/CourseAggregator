using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CourseAggregator.Data;
using CourseAggregator.Models;
using CourseAggregator.Services; // для DuplicateDetectionService

namespace CourseAggregator.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DuplicatesModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly DuplicateDetectionService _detectionService;

        public DuplicatesModel(ApplicationDbContext context, DuplicateDetectionService detectionService)
        {
            _context = context;
            _detectionService = detectionService;
        }

        public List<DuplicateGroup> DuplicateGroups { get; set; } = new();

        [BindProperty]
        public int CanonicalCourseId { get; set; }

        [BindProperty]
        public int GroupId { get; set; }

        public async Task OnGetAsync()
        {
            DuplicateGroups = await _context.DuplicateGroups
                .Include(g => g.CourseDuplicates)
                .ThenInclude(cd => cd.Course)
                .ThenInclude(c => c.Platform)
                .Where(g => !g.IsResolved)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostMergeAsync()
        {
            var group = await _context.DuplicateGroups
                .Include(g => g.CourseDuplicates)
                .ThenInclude(cd => cd.Course)
                .ThenInclude(c => c.Reviews)
                .FirstOrDefaultAsync(g => g.Id == GroupId);

            if (group == null) return NotFound();

            var canonical = group.CourseDuplicates.FirstOrDefault(cd => cd.CourseId == CanonicalCourseId)?.Course;
            if (canonical == null) return NotFound();

            var others = group.CourseDuplicates.Where(cd => cd.CourseId != CanonicalCourseId).Select(cd => cd.Course);

            foreach (var other in others)
            {
                // Перенос отзывов
                foreach (var review in other.Reviews)
                {
                    review.CourseId = canonical.Id;
                }

                // Перенос избранного (если есть таблица SavedCourses)
                // Удаление дубля
                _context.Courses.Remove(other);
            }

            group.IsResolved = true;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Курсы успешно объединены.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostIgnoreAsync(int groupId)
        {
            var group = await _context.DuplicateGroups.FindAsync(groupId);
            if (group != null)
            {
                group.IsResolved = true;
                group.Notes = "Помечено как ложное срабатывание";
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // Новый обработчик для ручного запуска поиска дубликатов
        public async Task<IActionResult> OnPostDetectAsync()
        {
            await _detectionService.DetectDuplicatesAsync();
            TempData["SuccessMessage"] = "Поиск дубликатов завершён.";
            return RedirectToPage();
        }
    }
}