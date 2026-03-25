using CourseAggregator.Data;
using CourseAggregator.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseAggregator.Services
{
    public class DashboardViewModel
    {
        public int NewCoursesCount { get; set; }
        public int PendingReportsCount { get; set; }
        public int CoursesWithBrokenLinks { get; set; }
        public int CoursesWithoutImage { get; set; }
        public List<TopCourse> TopCoursesByClicks { get; set; } = new();
        public List<TopPlatform> TopPlatformsByRevenue { get; set; } = new();
        public List<Report> RecentReports { get; set; } = new();
    }

    public class TopCourse
    {
        public string Title { get; set; } = string.Empty;
        public int ClicksCount { get; set; }
    }

    public class TopPlatform
    {
        public string Name { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }

    public class DashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly LinkCheckerService _linkChecker;

        public DashboardService(ApplicationDbContext context, LinkCheckerService linkChecker)
        {
            _context = context;
            _linkChecker = linkChecker;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var now = DateTime.UtcNow;
            var weekAgo = now.AddDays(-7);

            var model = new DashboardViewModel
            {
                NewCoursesCount = await _context.Courses.CountAsync(c => c.PublishedDate >= weekAgo),
                PendingReportsCount = await _context.Reports.CountAsync(r => r.Status == ReportStatus.New),
                CoursesWithoutImage = await _context.Courses.CountAsync(c => string.IsNullOrEmpty(c.ImageUrl)),
                RecentReports = await _context.Reports
                    .Include(r => r.Course)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            // Топ курсов по кликам (нужно поле ClicksCount)
            model.TopCoursesByClicks = await _context.Courses
                .Where(c => c.ClicksCount > 0)
                .OrderByDescending(c => c.ClicksCount)
                .Take(5)
                .Select(c => new TopCourse { Title = c.Title, ClicksCount = c.ClicksCount })
                .ToListAsync();

            // Топ платформ по доходу (заглушка)
            model.TopPlatformsByRevenue = new List<TopPlatform>();

            // Курсы с битыми ссылками (проверка первых 50)
            var allCourses = await _context.Courses.ToListAsync();
            var brokenLinks = new List<Course>();
            foreach (var course in allCourses.Take(50))
            {
                if (!await _linkChecker.IsLinkWorkingAsync(course.Url))
                    brokenLinks.Add(course);
            }
            model.CoursesWithBrokenLinks = brokenLinks.Count;

            return model;
        }
    }
}