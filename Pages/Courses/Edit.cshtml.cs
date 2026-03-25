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
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Course Course { get; set; } = new();

        public SelectList Platforms { get; set; } = default!;
        public SelectList Categories { get; set; } = default!;
        public SelectList DifficultyLevels { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Course = await _context.Courses.FindAsync(id);
            if (Course == null)
            {
                return NotFound();
            }

            await LoadSelectLists();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectLists();
                return Page();
            }

            var courseToUpdate = await _context.Courses.FindAsync(Course.Id);
            if (courseToUpdate == null)
            {
                return NotFound();
            }

            // Обновляем поля
            courseToUpdate.Title = Course.Title;
            courseToUpdate.Description = Course.Description;
            courseToUpdate.Url = Course.Url;
            courseToUpdate.ImageUrl = Course.ImageUrl;
            courseToUpdate.Price = Course.Price;
            courseToUpdate.PlatformId = Course.PlatformId;
            courseToUpdate.CategoryId = Course.CategoryId;
            courseToUpdate.Language = Course.Language;
            courseToUpdate.DurationHours = Course.DurationHours;
            courseToUpdate.Difficulty = Course.Difficulty;
            courseToUpdate.IsActive = Course.IsActive;
            courseToUpdate.LastUpdated = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Курс успешно обновлён.";
            return RedirectToPage("./Details", new { id = Course.Id });
        }

        private async Task LoadSelectLists()
        {
            var platforms = await _context.Platforms.ToListAsync();
            Platforms = new SelectList(platforms, "Id", "Name", Course.PlatformId);

            var categories = await _context.Categories.ToListAsync();
            Categories = new SelectList(categories, "Id", "Name", Course.CategoryId);

            DifficultyLevels = new SelectList(Enum.GetValues(typeof(DifficultyLevel))
                .Cast<DifficultyLevel>()
                .Select(d => new { Value = d, Text = d.ToString() }),
                "Value", "Text", Course.Difficulty);
        }
    }
}