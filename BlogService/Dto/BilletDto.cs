public class BilletDto
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public List<Tag> Tags { get; } = [];

    public void FromModel(Billet billet)
    {
        Id = billet.Id;
        Titre = billet.Titre;
        Tags.Clear();
        Tags.AddRange(billet.Tags);
    }
}
