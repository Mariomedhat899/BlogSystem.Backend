namespace BlogSystem.Backend.Dtos
{
    public class UpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Excerpt { get; set; }
        public int CategoryId { get; set; }

    }
}
