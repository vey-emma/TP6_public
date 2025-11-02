using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/post")]
public class PostController : ControllerBase
{
    [HttpGet]
    public List<Post> GetTaches()
    {
        var db = new BlogContext();
        return db.Posts.Include(p => p.Tags).ToList();
    }

    [HttpGet("{id}")]
    public Post GetPost(int id)
    {
        var db = new BlogContext();
        return db.Posts.Include(p => p.Tags).Where(p => p.Id == id).First();
    }

    [HttpPost]
    public Post NewPost(string Contenu)
    {
        var db = new BlogContext();
        var post = new Post { Contenu = Contenu };
        db.Posts.Add(post);
        db.SaveChanges();
        return post;
    }

    [HttpPut("{id}")]
    public Post UpdatePost(int id, string Contenu)
    {
        var db = new BlogContext();
        var post = db.Posts.Where(p => p.Id == id).First();
        post.Contenu = Contenu;
        db.SaveChanges();
        return post;
    }

    [HttpDelete("{id}")] // Répond aux requêtes HTTP DELETE sur "api/tache/{id}"
    public void DeleteTache(int id)
    {
        var db = new BlogContext();
        var post = db.Posts.Where(p => p.Id == id).First();
        db.Posts.Remove(post);
        db.SaveChanges();
    }
}
