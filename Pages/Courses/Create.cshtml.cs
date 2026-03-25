using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CourseAggregator.Data;
using CourseAggregator.Models;

namespace CourseAggregator.Pages.Courses
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Course Course { get; set; } = new();

        public SelectList Platforms { get; set; } = default!;
        public SelectList Categories { get; set; } = default!;
        public SelectList DifficultyLevels { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await LoadSelectLists();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectLists();
                return Page();
            }

            Course.PublishedDate = DateTime.Now;
            Course.LastUpdated = DateTime.Now;
            Course.IsActive = true;
            Course.Rating = 0;
            Course.ReviewsCount = 0;

            _context.Courses.Add(Course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Курс \"{Course.Title}\" успешно добавлен!";
            return RedirectToPage("./Index");
        }

        private async Task LoadSelectLists()
        {
            var platforms = await _context.Platforms.ToListAsync();
            Platforms = new SelectList(platforms, "Id", "Name");

            var categories = await _context.Categories.ToListAsync();
            Categories = new SelectList(categories, "Id", "Name");

            DifficultyLevels = new SelectList(Enum.GetValues(typeof(DifficultyLevel))
                .Cast<DifficultyLevel>()
                .Select(d => new { Value = d, Text = d.ToString() }),
                "Value", "Text");
        }
    }
}