using System.ComponentModel.DataAnnotations;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class Report
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        [Display(Name = "Пользователь")]
        public string? UserId { get; set; }

        [Display(Name = "Имя")]
        public string? ReporterName { get; set; }

        [Display(Name = "Email")]
        [EmailAddress]
        public string? ReporterEmail { get; set; }

        [Display(Name = "Тип жалобы")]
        public ReportType Type { get; set; }

        [Display(Name = "Комментарий")]
        public string? Comment { get; set; }

        [Display(Name = "Дата")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "Статус")]
        public ReportStatus Status { get; set; }

        [Display(Name = "Заметка администратора")]
        public string? AdminNote { get; set; }
    }

    public enum ReportType
    {
        [Display(Name = "Битая ссылка")]
        BrokenLink,

        [Display(Name = "Неверная цена")]
        WrongPrice,

        [Display(Name = "Устаревший курс")]
        Outdated,

        [Display(Name = "Другое")]
        Other
    }

    public enum ReportStatus
    {
        [Display(Name = "Новая")]
        New,

        [Display(Name = "В обработке")]
        InProgress,

        [Display(Name = "Решена")]
        Resolved,

        [Display(Name = "Отклонена")]
        Rejected
    }
}