// Example: navigation fix-up and the three ways to connect objects.
// Module: entity-framework-core/05-relationships (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Fixup
{
    // Connect by navigation, by foreign key, or by adding to the collection: all end in the same row.
    public static int[] ThreeWaysToConnect(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author julie = context.Authors.Single(a => a.Name == "Julie");

        var byNavigation = new Book { Title = "A", Author = julie };
        var byKey = new Book { Title = "B", AuthorId = julie.Id };
        var byCollection = new Book { Title = "C" };
        julie.Books.Add(byCollection);

        context.Books.AddRange(byNavigation, byKey);
        context.SaveChanges();
        return [byNavigation.AuthorId, byKey.AuthorId, byCollection.AuthorId];
    }

    // Fix-up: after DetectChanges the navigation on the other side is filled in, without any query.
    public static (bool inCollection, bool referenceSet) FixupWorksWithoutQuery(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Single(a => a.Name == "Jon");

        var book = new Book { Title = "New" , AuthorId = jon.Id };
        context.Books.Add(book);
        return (jon.Books.Contains(book), ReferenceEquals(book.Author, jon));
    }

    // A new parent with new children: one SaveChanges inserts the parent first and fills the keys.
    public static (int authorId, int[] bookAuthorIds) NewGraph(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var author = new Author { Name = "Eric", Books = [new Book { Title = "X" }, new Book { Title = "Y" }] };
        context.Authors.Add(author);
        context.SaveChanges();
        return (author.Id, author.Books.Select(b => b.AuthorId).ToArray());
    }
}

public static class OneToOneFixup
{
    // Gotcha: in ONE context a second dependent replaces the tracked one, so no unique-index error appears.
    public static (int saved, int profiles, string bio) SecondProfileReplacesFirst(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Include(a => a.Profile).Single(a => a.Name == "Jon");
        context.Profiles.Add(new AuthorProfile { AuthorId = jon.Id, Bio = "replacement" });
        int saved = context.SaveChanges();
        return (saved, context.Profiles.Count(), context.Profiles.Single().Bio!);
    }
}
