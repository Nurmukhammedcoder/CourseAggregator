using Microsoft.AspNetCore.Identity;
using CourseAggregator.Models;
namespace CourseAggregator.Models
{
    public class UserSubscription
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public IdentityUser User { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public DateTime SubscribedAt { get; set; }
    }
}