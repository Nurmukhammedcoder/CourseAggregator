using System.ComponentModel.DataAnnotations;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [Display(Name = "Имя")]
        [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
        public string AuthorName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        public string? AuthorEmail { get; set; }

        [Required(ErrorMessage = "Отзыв обязателен")]
        [Display(Name = "Отзыв")]
        [StringLength(2000, ErrorMessage = "Отзыв не должен превышать 2000 символов")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Рейтинг обязателен")]
        [Range(1, 5, ErrorMessage = "Рейтинг должен быть от 1 до 5")]
        [Display(Name = "Рейтинг")]
        public int Rating { get; set; }

        [Display(Name = "Дата отзыва")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Курс")]
        public int CourseId { get; set; }
        public Course? Course { get; set; }
    }
}