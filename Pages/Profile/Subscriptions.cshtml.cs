using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CourseAggregator.Data;
using CourseAggregator.Models;

namespace CourseAggregator.Pages.Profile
{
    [Authorize]
    public class SubscriptionsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public SubscriptionsModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Category> AllCategories { get; set; } = new();
        public List<int> SubscribedCategoryIds { get; set; } = new();

        [BindProperty]
        public int[] SelectedCategoryIds { get; set; } = Array.Empty<int>();

        public async Task OnGetAsync()
        {
            AllCategories = await _context.Categories.ToListAsync();
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                SubscribedCategoryIds = await _context.UserSubscriptions
                    .Where(s => s.UserId == user.Id)
                    .Select(s => s.CategoryId)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var existing = await _context.UserSubscriptions
                .Where(s => s.UserId == user.Id)
                .ToListAsync();
            _context.UserSubscriptions.RemoveRange(existing);

            foreach (var catId in SelectedCategoryIds)
            {
                _context.UserSubscriptions.Add(new UserSubscription
                {
                    UserId = user.Id,
                    CategoryId = catId,
                    SubscribedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Подписки обновлены.";
            return RedirectToPage();
        }
    }
}