namespace BlogSystem.Backend.Dtos
{
    public class BlogPostResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Context { get; set; } = string.Empty;
        public string? excerpt { get; set; }

        public string Slug { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public UserResponseDto Author { get; set; } = new();

        public string CategoryName { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
    }
}
