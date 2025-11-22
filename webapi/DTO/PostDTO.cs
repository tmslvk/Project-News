using System.ComponentModel.DataAnnotations;
using webapi.Model;

namespace webapi.DTO
{
    public class PostDTO
    {
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? Subtitle { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public User Author { get; set; }
        public int UserId { get; set; }
    }
}
