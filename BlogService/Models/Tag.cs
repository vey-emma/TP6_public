public class Tag
{
    public int Id { get; set; }
    public string Texte { get; set; }
    public List<Billet> Billets { get; } = [];
}
