using Examples;
using Solutions;

namespace Tests;

public class Ex01_ConventionsTests
{
    [Fact]
    public void Script_NullabilityComesFromTheTypes()
    {
        string script = Conventions.Script();

        Assert.Contains("\"Name\" TEXT NOT NULL", script);
        Assert.Contains("\"Description\" TEXT NULL", script);
        Assert.Contains("\"StockLevel\" INTEGER NULL", script);
        Assert.Contains("\"Price\" TEXT NOT NULL", script);
    }

    [Fact]
    public void RelatedEntityIsDiscoveredWithoutDbSet() =>
        Assert.Equal(["Category", "Products"], Conventions.TableNames());
}

public class Ex02_FluentApiTests
{
    [Fact]
    public void Script_ReflectsFluentConfiguration()
    {
        string script = Fluent.Script();

        Assert.Contains("CREATE TABLE \"customers\"", script);
        Assert.Contains("\"email_address\" TEXT NOT NULL", script);
        Assert.Contains("DEFAULT (CURRENT_TIMESTAMP)", script);
        Assert.Contains("CREATE UNIQUE INDEX \"IX_customers_email_address\"", script);
        Assert.DoesNotContain("InternalNote", script);
        Assert.DoesNotContain("Display", script);
    }

    [Fact]
    public void DatabaseDefault_IsReadBackAfterSave() =>
        Assert.Equal((0m, 100m, 100m), Fluent.DefaultValueBehaviour());
}

public class Ex03_AnnotationsTests
{
    [Fact]
    public void Script_ReflectsAnnotations()
    {
        string script = Annotations.Script();

        Assert.Contains("CREATE TABLE \"books\"", script);
        Assert.Contains("\"isbn13\" TEXT NULL", script);
        Assert.DoesNotContain("Label", script);
    }

    [Fact]
    public void FluentApiOverridesAnnotations() =>
        Assert.Equal((200, 50), Annotations.TitleMaxLength());
}

public class Ex04_KeysTests
{
    [Fact]
    public void Script_HasCompositeAndAlternateKeys()
    {
        string script = Keys.Script();

        Assert.Contains("PRIMARY KEY (\"OrderId\", \"LineNumber\")", script);
        Assert.Contains("UNIQUE (\"Serial\")", script);
    }

    [Fact]
    public void GuidKey_IsAssignedOnAdd() =>
        Assert.Equal((true, true), Keys.GuidKeyIsGeneratedOnAdd());

    [Fact]
    public void IntKey_IsAssignedBySaveChanges()
    {
        (int before, int after) = Keys.IntKeyIsGeneratedByDatabase();

        Assert.Equal(0, before);
        Assert.True(after > 0);
    }

    [Fact]
    public void CompositeKey_RejectsDuplicates() =>
        Assert.Equal(("InvalidOperationException", "DbUpdateException"), Keys.CompositeKeyRejectsDuplicates());
}

public class Ex05_InspectionTests
{
    [Fact]
    public void ProductProperties_ShowKeyAndNullability()
    {
        List<string> properties = Inspection.ProductProperties();

        Assert.Contains("Id: Int32 [key]", properties);
        Assert.Contains("Description: String?", properties);
        Assert.Contains("StockLevel: Int32?", properties);
    }

    [Fact]
    public void DebugView_MentionsEntityAndIndex()
    {
        string view = Inspection.ShortDebugView();

        Assert.Contains("Customer", view);
        Assert.Contains("Email Unique", view);
    }
}

public class SolutionTests
{
    [Fact]
    public void Script_CoversAllThreeEntities()
    {
        string script = Exercises.Script();

        Assert.Contains("\"Name\" TEXT NOT NULL", script);
        Assert.Contains("CREATE UNIQUE INDEX \"IX_publishers_Name_Country\"", script);
        Assert.DoesNotContain("Website", script);
        Assert.Contains("PRIMARY KEY (\"StudentId\", \"CourseId\")", script);
    }

    [Fact]
    public void Describe_ReadsMetadata()
    {
        Assert.Equal((false, 80), Exercises.Describe("Author", "Name"));
        Assert.Equal((true, null), Exercises.Describe("Author", "Bio"));
    }
}
