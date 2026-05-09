using System.ComponentModel.DataAnnotations;

namespace BlogSystem.Backend.Entities
{
    public class Comment : BaseEntity
    {
        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public int PostId { get; set; }

        public BlogPost? Post { get; set; }

        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser? Author { get; set; }

    }
}
