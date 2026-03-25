using CourseAggregator.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using CourseAggregator.Models;
namespace CourseAggregator.Services
{
    public class LinkCheckerBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<LinkCheckerBackgroundService> _logger;

        public LinkCheckerBackgroundService(IServiceProvider services, ILogger<LinkCheckerBackgroundService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _services.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var linkChecker = scope.ServiceProvider.GetRequiredService<LinkCheckerService>();

                        // Здесь можно реализовать логику периодической проверки
                        _logger.LogInformation("Link checker background task running");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in link checker background service");
                }

                // Запускать раз в день
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}