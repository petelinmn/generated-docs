using Examples;
using Microsoft.EntityFrameworkCore;
using Solutions;

namespace Tests;

public class Ex02_ConventionsTests
{
    [Fact]
    public void OrderToCustomer_IsRequiredAndCascades()
    {
        using var db = new ShopDatabase();
        Assert.Equal(("CustomerId", true, DeleteBehavior.Cascade), Conventions.OrderToCustomer(db));
    }

    [Fact]
    public void EmployeeToManager_IsOptional()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((false, DeleteBehavior.SetNull), Conventions.EmployeeToManager(db));
    }

    [Fact]
    public void ProfileKey_IsUnique() => Assert.True(Conventions.ProfileKeyIsUnique(new LibraryDatabase()));

    [Fact]
    public void JoinTable_UsesBothSides()
    {
        using var db = new LibraryDatabase();
        (string table, string[] columns) = Conventions.JoinTable(db);
        Assert.Equal("BookTag", table);
        Assert.Equal(["BooksId", "TagsId"], columns);
    }
}

public class Ex03_FixupTests
{
    [Fact]
    public void ThreeWays_GiveTheSameKey()
    {
        using var db = new LibraryDatabase();
        int[] keys = Fixup.ThreeWaysToConnect(db);
        Assert.Single(keys.Distinct());
        Assert.NotEqual(0, keys[0]);
    }

    [Fact]
    public void Fixup_FillsTheOtherSide()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((true, true), Fixup.FixupWorksWithoutQuery(db));
    }

    [Fact]
    public void NewGraph_FillsForeignKeys()
    {
        using var db = new LibraryDatabase();
        (int id, int[] bookAuthors) = Fixup.NewGraph(db);
        Assert.Equal([id, id], bookAuthors);
    }
}

public class Ex03_OneToOneTests
{
    [Fact]
    public void SecondProfileInSameContext_ReplacesTheFirst()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((2, 1, "replacement"), OneToOneFixup.SecondProfileReplacesFirst(db));
    }
}

public class Ex04_DeleteBehaviorTests
{
    [Fact]
    public void Cascade_RemovesOrdersAndLines()
    {
        using var db = new ShopDatabase();
        Assert.Equal((2, 3, 4), DeleteBehaviors.CascadeInShop(db));
    }

    [Fact]
    public void Restrict_BlocksTheDelete()
    {
        using var db = new LibraryDatabase();
        Assert.Equal(("DbUpdateException", 2), DeleteBehaviors.RestrictBlocksDelete(db));
    }

    [Fact]
    public void SetNull_KeepsReports()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((2, 2), DeleteBehaviors.SetNullOnManagerDelete(db));
    }

    [Fact]
    public void Cascade_WorksEvenWhenDependentsAreNotLoaded()
    {
        using var db = new ShopDatabase();
        Assert.Equal(0, DeleteBehaviors.CascadeWithoutLoadingDependents(db));
    }
}

public class Ex05_ManyToManyTests
{
    [Fact]
    public void BooksWithTag_NeverMentionsTheJoinTable()
    {
        using var db = new LibraryDatabase();
        Assert.Equal(["C# in Depth", "EF Core in Action"], ManyToMany.BooksWithTag(db, "dotnet"));
    }

    [Fact]
    public void AddTag_InsertsOneJoinRow()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((5, 6), ManyToMany.AddTag(db));
    }

    [Fact]
    public void DeleteTag_RemovesJoinRows()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((5, 3), ManyToMany.DeleteTag(db));
    }
}

public class Ex06_LoadingTests
{
    [Fact]
    public void Include_Matters()
    {
        using var db = new ShopDatabase();
        Assert.Equal((0, 2), RelationQueries.IncludeMatters(db));
    }

    [Fact]
    public void FilteredInclude_LoadsOnlyMatching()
    {
        using var db = new ShopDatabase();
        Assert.Equal(1, RelationQueries.FilteredInclude(db));
    }

    [Fact]
    public void OptionalNavigation_KeepsRowsWithoutManager()
    {
        using var db = new LibraryDatabase();
        Assert.Equal(["Ann:Boss", "Bob:Boss", "Boss:-"], RelationQueries.OptionalNavigationKeepsRows(db));
    }

    [Fact]
    public void Profiles_AllowMissingOnes()
    {
        using var db = new LibraryDatabase();
        Assert.Equal(new string?[] { "Writes about C#", null }, RelationQueries.Profiles(db));
    }
}

public class SolutionTests
{
    [Fact]
    public void Exercise1_SecondProfileIsRejected()
    {
        using var db = new LibraryDatabase();
        Assert.Equal((1, true), Exercises.AddProfileTwice(db));
    }

    [Fact]
    public void Exercise2_AllTags()
    {
        using var db = new LibraryDatabase();
        Assert.Equal(["EF Core in Action"], Exercises.BooksWithAllTags(db, "dotnet", "data"));
        Assert.Equal(["C# in Depth", "EF Core in Action"], Exercises.BooksWithAllTags(db, "dotnet"));
    }

    [Fact]
    public void Exercise3_Hierarchy()
    {
        using var db = new LibraryDatabase();
        (string[] reports, int roots) = Exercises.Hierarchy(db, "Boss");
        Assert.Equal(["Ann", "Bob"], reports);
        Assert.Equal(1, roots);
    }

    [Fact]
    public void Exercise4_RemoveCustomer()
    {
        using var db = new ShopDatabase();
        Assert.Equal((2, 3), Exercises.RemoveCustomer(db, "Ada"));
    }
}
