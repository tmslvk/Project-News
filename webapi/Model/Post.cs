using System;
using System.ComponentModel.DataAnnotations;
using webapi.Model;

namespace WebApp.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "The title must not exceed 100 characters.")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Url(ErrorMessage = "Invalid image URL format.")]
        [Display(Name = "Image (URL)")]
        public string? ImageUrl { get; set; }

        [StringLength(200, ErrorMessage = "The subtitle must not exceed 200 characters.")]
        [Display(Name = "Subtitle")]
        public string? Subtitle { get; set; }

        [Required(ErrorMessage = "Post content is required.")]
        [Display(Name = "Post Content")]
        [DataType(DataType.MultilineText)]
        [StringLength(8000, ErrorMessage = "The subtitle must not exceed 8000 characters.")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Updated At")]
        public DateTime? UpdatedAt { get; set; }
        public User Author { get; set; }
        public int UserId { get; set; }
        public int LikesCount { get; set; } = 0;
        public List<DeletedPost?> DeletedPosts { get; set; } = new();
        public bool DeletionStatus { get; set; } = false;
    }
}
