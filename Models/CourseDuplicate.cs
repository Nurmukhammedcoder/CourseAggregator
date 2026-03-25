using System.ComponentModel.DataAnnotations;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class CourseDuplicate
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public int DuplicateGroupId { get; set; }
        public DuplicateGroup DuplicateGroup { get; set; } = null!;

        [Display(Name = "Степень схожести")]
        public float SimilarityScore { get; set; }
    }
}