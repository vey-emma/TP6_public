using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/tag")]
public class TagController : ControllerBase
{
    [HttpGet]
    public List<Tag> GetTags()
    {
        var db = new BlogContext();
        return db.Tags.Include(t => t.Posts).ToList();
    }

    [HttpPost("{postId}/{texteTag}")]
    public Post AddTag(int postId, string texteTag)
    {
        var db = new BlogContext();
        var post = db.Posts.Where(p => p.Id == postId).First();
        var tag = new Tag { Texte = texteTag };
        post.Tags.Add(tag);
        db.SaveChanges();
        return post;
    }

    [HttpDelete("{postId}/{texteTag}")]
    public Post RemoveTag(int postId, string texteTag)
    {
        var db = new BlogContext();
        var post = db.Posts.Where(p => p.Id == postId).First();
        var tag = post.Tags.Where(t => t.Texte == texteTag).First();
        post.Tags.Remove(tag);
        db.SaveChanges();
        return post;
    }
}
