using CourseAggregator.Models;
namespace CourseAggregator.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Проверяем, есть ли уже данные
            if (context.Courses.Any() || context.Platforms.Any() || context.Categories.Any())
            {
                return; // База уже была заполнена
            }

            // Сохраняем seed данные
            context.SaveChanges();
        }
    }
}