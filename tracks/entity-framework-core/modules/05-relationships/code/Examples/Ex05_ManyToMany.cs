// Example: many-to-many with skip navigations, and queries across the join table.
// Module: entity-framework-core/05-relationships (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class ManyToMany
{
    // Books of a tag, without ever mentioning the join table.
    public static string[] BooksWithTag(LibraryDatabase db, string tag)
    {
        using LibraryContext context = db.CreateContext();
        return context.Books
            .Where(b => b.Tags.Any(t => t.Name == tag))
            .OrderBy(b => b.Title)
            .Select(b => b.Title)
            .ToArray();
    }

    // Adding a tag to a book inserts one row into the join table.
    public static (int before, int after) AddTag(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Book book = context.Books.Include(b => b.Tags).Single(b => b.Title == "Programming EF");
        int before = JoinRows(context);
        Tag dotnet = context.Tags.Single(t => t.Name == "dotnet");
        book.Tags.Add(dotnet);
        context.SaveChanges();
        return (before, JoinRows(context));
    }

    // Deleting a tag removes its join rows automatically (cascade on the join entity).
    public static (int before, int after) DeleteTag(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        int before = JoinRows(context);
        Tag data = context.Tags.Single(t => t.Name == "data");
        context.Tags.Remove(data);
        context.SaveChanges();
        return (before, JoinRows(context));
    }

    static int JoinRows(LibraryContext context) =>
        context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS \"Value\" FROM \"BookTag\"").Single();
}
