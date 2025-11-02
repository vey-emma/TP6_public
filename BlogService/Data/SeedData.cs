using System.Security.Cryptography.X509Certificates;

public static class SeedData
{
    public static void Initialize()
    {
        using var db = new BlogContext();

        if (db.Posts.Any())
        {
            return;
        }

        var tagVoyage = new Tag { Texte = "Voyage" };
        var tagProg = new Tag { Texte = "Programmation" };
        var tagCuisine = new Tag { Texte = "Cuisine" };
        var tagCSharp = new Tag { Texte = "C#" };
        var tagAsie = new Tag { Texte = "Asie" };

        var p1 = new Post();
        p1.Contenu = "Post 1 - Nouveautés C# 12";
        p1.Tags.AddRange(tagProg, tagCSharp);

        var p2 = new Post();
        p2.Contenu = "Post 2 - Bien débuter avec EF Core";
        p2.Tags.AddRange(tagProg, tagCSharp);

        var p3 = new Post();
        p3.Contenu = "Post 3 - Un simple post sur .NET";
        p3.Tags.AddRange(tagProg);

        // Posts sur le voyage
        var p4 = new Post();
        p4.Contenu = "Post 4 - Mon voyage au Japon";
        p4.Tags.AddRange(tagVoyage, tagAsie);

        var p5 = new Post();
        p5.Contenu = "Post 5 - Visiter Kyoto";
        p5.Tags.AddRange(tagVoyage, tagAsie);

        // Posts sur la cuisine
        var p6 = new Post();
        p6.Contenu = "Post 6 - Recette des Okonomiyaki";
        p6.Tags.AddRange(tagCuisine, tagAsie);

        var p7 = new Post();
        p7.Contenu = "Post 7 - Les pâtes carbonara";
        p7.Tags.AddRange(tagCuisine);

        // Post sans tag
        var p8 = new Post();
        p8.Contenu = "Post 8 - Post divers sans catégorie";

        db.Posts.AddRange(p1, p2, p3, p4, p5, p6, p7, p8);
        db.SaveChanges();
    }
}
