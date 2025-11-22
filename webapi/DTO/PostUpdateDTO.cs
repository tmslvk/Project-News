namespace webapi.DTO
{
    public class PostUpdateDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string? ImageUrl { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
