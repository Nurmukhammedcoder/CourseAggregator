using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CourseAggregator.Data;
using CourseAggregator.Models;

namespace CourseAggregator.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ReportsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ReportsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Report> Reports { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public ReportStatus? FilterStatus { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Reports
                .Include(r => r.Course)
                .AsQueryable();

            if (FilterStatus.HasValue)
            {
                query = query.Where(r => r.Status == FilterStatus.Value);
            }

            Reports = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(int reportId, ReportStatus newStatus, string adminNote)
        {
            var report = await _context.Reports.FindAsync(reportId);
            if (report == null) return NotFound();

            report.Status = newStatus;
            report.AdminNote = adminNote;
            await _context.SaveChangesAsync();

            return RedirectToPage(new { FilterStatus });
        }
    }
}