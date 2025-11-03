using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/billet")]
public class BilletController : ControllerBase
{
    [HttpGet]
    public List<Billet> RecupererBillets()
    {
        var db = new BlogContext();
        return db.Billets.Include(p => p.Tags).ToList();
    }

    [HttpGet("{id}")]
    public Billet RecupererBillet(int id)
    {
        var db = new BlogContext();
        return db.Billets.Include(p => p.Tags).Where(p => p.Id == id).First();
    }

    [HttpPost]
    public Billet AjouterBillet(string Titre)
    {
        var db = new BlogContext();
        var billet = new Billet { Titre = Titre };
        db.Billets.Add(billet);
        db.SaveChanges();
        return billet;
    }

    [HttpPut("{id}")]
    public Billet ModifierBillet(int id, string Titre)
    {
        var db = new BlogContext();
        var billet = db.Billets.Where(p => p.Id == id).First();
        billet.Titre = Titre;
        db.SaveChanges();
        return billet;
    }

    [HttpDelete("{id}")] // Répond aux requêtes HTTP DELETE sur "api/tache/{id}"
    public void SupprimerBillet(int id)
    {
        var db = new BlogContext();
        var billet = db.Billets.Where(p => p.Id == id).First();
        db.Billets.Remove(billet);
        db.SaveChanges();
    }
}
