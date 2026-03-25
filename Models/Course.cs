using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название курса обязательно")]
        [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
        [Display(Name = "Название курса")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Ссылка на курс обязательна")]
        [Url(ErrorMessage = "Введите корректный URL")]
        [Display(Name = "Ссылка на курс")]
        public string Url { get; set; } = string.Empty;

        [Display(Name = "Изображение")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0, 1000000, ErrorMessage = "Цена должна быть от 0 до 1 000 000")]
        [Display(Name = "Цена (₽)")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        public bool IsFree => Price == 0;

        [Display(Name = "Платформа")]
        public int PlatformId { get; set; }
        public Platform? Platform { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Display(Name = "Язык")]
        public string Language { get; set; } = "Русский";

        [Display(Name = "Продолжительность (часы)")]
        [Range(0, 1000, ErrorMessage = "Продолжительность должна быть от 0 до 1000 часов")]
        public int DurationHours { get; set; }

        [Display(Name = "Уровень сложности")]
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.AllLevels;

        [Display(Name = "Рейтинг")]
        [Range(0, 5, ErrorMessage = "Рейтинг должен быть от 0 до 5")]
        public double Rating { get; set; }

        [Display(Name = "Количество отзывов")]
        public int ReviewsCount { get; set; }

        [Display(Name = "Дата публикации")]
        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; } = DateTime.Now;

        [Display(Name = "Последнее обновление")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public List<Review> Reviews { get; set; } = [];

        [Display(Name = "Доступен")]
        public bool IsActive { get; set; } = true;
        [Display(Name = "Количество переходов")]
        public int ClicksCount { get; set; }
    }

    public enum DifficultyLevel
    {
        [Display(Name = "Начинающий")]
        Beginner,
        [Display(Name = "Средний")]
        Intermediate,
        [Display(Name = "Продвинутый")]
        Advanced,
        [Display(Name = "Все уровни")]
        AllLevels

    }
    
}