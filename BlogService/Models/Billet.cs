public class Billet
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public List<Tag> Tags { get; } = [];
}
