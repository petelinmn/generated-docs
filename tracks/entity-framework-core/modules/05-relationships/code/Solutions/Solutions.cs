// Solutions to the exercises of module entity-framework-core/05-relationships.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: give an author a profile, and make sure a second profile for the same author is rejected.
    public static (int first, bool secondRejected) AddProfileTwice(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author julie = context.Authors.Single(a => a.Name == "Julie");
        context.Profiles.Add(new AuthorProfile { AuthorId = julie.Id, Bio = "first" });
        int first = context.SaveChanges();

        // A new context: in the same one, fix-up would replace the tracked profile instead of failing.
        using LibraryContext other = db.CreateContext();
        other.Profiles.Add(new AuthorProfile { AuthorId = julie.Id, Bio = "second" });
        bool rejected;
        try
        {
            other.SaveChanges();
            rejected = false;
        }
        catch (DbUpdateException)
        {
            rejected = true;
        }

        return (first, rejected);
    }

    // Exercise 2: titles of books that carry ALL the given tags.
    public static string[] BooksWithAllTags(LibraryDatabase db, params string[] tags)
    {
        using LibraryContext context = db.CreateContext();
        return context.Books
            .Where(b => tags.All(tag => b.Tags.Any(t => t.Name == tag)))
            .OrderBy(b => b.Title)
            .Select(b => b.Title)
            .ToArray();
    }

    // Exercise 3: names of the direct reports of a manager, and the number of employees without a manager.
    public static (string[] reports, int roots) Hierarchy(LibraryDatabase db, string manager)
    {
        using LibraryContext context = db.CreateContext();
        string[] reports = context.Employees
            .Where(e => e.Manager!.Name == manager)
            .OrderBy(e => e.Name)
            .Select(e => e.Name)
            .ToArray();
        return (reports, context.Employees.Count(e => e.ManagerId == null));
    }

    // Exercise 4: delete a shop customer together with their orders and return what is left.
    public static (int customers, int orders) RemoveCustomer(ShopDatabase db, string name)
    {
        using ShopContext context = db.CreateContext();
        context.Customers.Remove(context.Customers.Single(c => c.Name == name));
        context.SaveChanges();
        return (context.Customers.Count(), context.Orders.Count());
    }
}
