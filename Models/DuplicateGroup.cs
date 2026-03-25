using System.ComponentModel.DataAnnotations;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class DuplicateGroup
    {
        public int Id { get; set; }

        [Display(Name = "Дата обнаружения")]
        public DateTime DetectedAt { get; set; }

        [Display(Name = "Разрешено")]
        public bool IsResolved { get; set; }

        [Display(Name = "Примечания")]
        public string? Notes { get; set; }

        public List<CourseDuplicate> CourseDuplicates { get; set; } = new();
    }
}