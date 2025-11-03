using System.Security.Cryptography.X509Certificates;

public static class SeedData
{
    public static void Initialize()
    {
        using var db = new BlogContext();

        if (db.Billets.Any())
        {
            return;
        }

        var tagVoyage = new Tag { Texte = "Voyage" };
        var tagProg = new Tag { Texte = "Programmation" };
        var tagCuisine = new Tag { Texte = "Cuisine" };
        var tagCSharp = new Tag { Texte = "C#" };
        var tagAsie = new Tag { Texte = "Asie" };

        var p1 = new Billet { Titre = "Billet 1 - Nouveautés C# 12" };
        p1.Tags.AddRange(tagProg, tagCSharp);

        var p2 = new Billet { Titre = "Billet 2 - Bien débuter avec EF Core" };
        p2.Tags.AddRange(tagProg, tagCSharp);

        var p3 = new Billet { Titre = "Billet 3 - Un simple POST sur .NET" };
        p3.Tags.AddRange(tagProg);

        var p4 = new Billet { Titre = "Billet 4 - Mon voyage au Japon" };
        p4.Tags.AddRange(tagVoyage, tagAsie);

        var p5 = new Billet { Titre = "Billet 5 - Visiter Kyoto" };
        p5.Tags.AddRange(tagVoyage, tagAsie);

        var p6 = new Billet { Titre = "Billet 6 - Recette des Okonomiyaki" };
        p6.Tags.AddRange(tagCuisine, tagAsie);

        var p7 = new Billet { Titre = "Billet 7 - Les pâtes carbonara" };
        p7.Tags.AddRange(tagCuisine);

        var p8 = new Billet { Titre = "Billet 8 - Humeur du jour" };

        db.Billets.AddRange(p1, p2, p3, p4, p5, p6, p7, p8);
        db.SaveChanges();
    }
}
