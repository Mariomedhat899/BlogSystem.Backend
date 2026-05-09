namespace BlogSystem.Backend.Entities
{
    public class Tag : BaseEntity
    {

        public string Name { get; set; }

        public ICollection<BlogPost> Blogposts { get; set; } = new List<BlogPost>();
    }
}
