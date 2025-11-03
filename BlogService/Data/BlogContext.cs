using Microsoft.EntityFrameworkCore;

public class BlogContext : DbContext
{
    private const string DbPath = "data.sqlite";

    public DbSet<Billet> Billets { get; set; }
    public DbSet<Tag> Tags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={DbPath}");
    }
}
