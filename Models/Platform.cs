using System.ComponentModel.DataAnnotations;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class Platform
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название платформы обязательно")]
        [Display(Name = "Название платформы")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "Логотип")]
        public string? LogoUrl { get; set; }

        [Display(Name = "Сайт")]
        [Url(ErrorMessage = "Введите корректный URL")]
        public string? Website { get; set; }

        public List<Course> Courses { get; set; } = [];
    }
}