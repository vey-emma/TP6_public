using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/tag")]
public class TagController : ControllerBase
{
    [HttpGet]
    public List<Tag> RecupererTags()
    {
        var db = new BlogContext();
        return db.Tags.Include(t => t.Billets).ToList();
    }

    [HttpPost("{billetId}/{texteTag}")]
    public Billet AjouterTag(int billetId, string texteTag)
    {
        var db = new BlogContext();
        var billet = db.Billets.Where(p => p.Id == billetId).First();
        var tag = new Tag { Texte = texteTag };
        billet.Tags.Add(tag);
        db.SaveChanges();
        return billet;
    }

    [HttpDelete("{billetId}/{texteTag}")]
    public Billet SupprimerTag(int billetId, string texteTag)
    {
        var db = new BlogContext();
        var billet = db.Billets.Where(p => p.Id == billetId).First();
        var tag = billet.Tags.Where(t => t.Texte == texteTag).First();
        billet.Tags.Remove(tag);
        db.SaveChanges();
        return billet;
    }
}
