using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CourseAggregator.Services;
using CourseAggregator.Models;
namespace CourseAggregator.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly DashboardService _dashboardService;

        public DashboardModel(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public DashboardViewModel DashboardData { get; set; } = new();

        public async Task OnGetAsync()
        {
            DashboardData = await _dashboardService.GetDashboardDataAsync();
        }
    }
}