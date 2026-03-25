using CourseAggregator.Data;
using CourseAggregator.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseAggregator.Services
{
    public class DuplicateDetectionService
    {
        private readonly ApplicationDbContext _context;

        public DuplicateDetectionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DetectDuplicatesAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.Platform)
                .ToListAsync();

            // Группировка по нормализованному названию (убираем пробелы, приводим к нижнему регистру)
            var groups = courses
                .GroupBy(c => c.Title.Trim().ToLower())
                .Where(g => g.Count() > 1)
                .ToList();

            foreach (var group in groups)
            {
                var duplicateGroup = new DuplicateGroup
                {
                    DetectedAt = DateTime.UtcNow,
                    IsResolved = false
                };
                _context.DuplicateGroups.Add(duplicateGroup);

                foreach (var course in group)
                {
                    _context.CourseDuplicates.Add(new CourseDuplicate
                    {
                        CourseId = course.Id,
                        DuplicateGroup = duplicateGroup,
                        SimilarityScore = 1.0f // для начала все точные совпадения
                    });
                }
            }

            // Можно добавить нечёткий поиск (Levenshtein) для похожих названий
            await _context.SaveChangesAsync();
        }
    }
}