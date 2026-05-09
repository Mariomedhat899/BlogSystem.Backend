using System.ComponentModel.DataAnnotations;

namespace BlogSystem.Backend.Entities
{
    public class BlogPost : BaseEntity
    {


        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public string AuthorId { get; set; } = string.Empty;

        public ApplicationUser? Author { get; set; }

        public string Status { get; set; } = "Draft";

        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();


        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
