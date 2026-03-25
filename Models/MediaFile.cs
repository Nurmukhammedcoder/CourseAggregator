using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class MediaFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? ThumbnailPath { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public string UploadedByUserId { get; set; } = string.Empty;
        public bool IsUsed { get; set; }
    }
}