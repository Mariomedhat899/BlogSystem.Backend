using System.Text.Json.Serialization;

namespace BlogSystem.Backend.Entities
{
    public class Category : BaseEntity
    {

        public string Name { get; set; }


        [JsonIgnore]
        public ICollection<BlogPost> Blogposts { get; set; } = new List<BlogPost>();
    }
}
