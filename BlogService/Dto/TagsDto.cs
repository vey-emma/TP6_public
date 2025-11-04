public class TagsDto
{
    public int Id { get; set; }
    public string Texte { get; set; }
    public List<Tag> Tags { get; } = [];

   public void FromModel(Tag tag)
   {
       Id = tag.Id;
       Texte = tag.Texte;
   }
}
