public class Post
{
    public int Id { get; set; }
    public string Contenu { get; set; }
    public List<Tag> Tags { get; } = [];
}
