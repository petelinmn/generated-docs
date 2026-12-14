// Tests for the exercise solutions of blazor/02-components-and-razor.
using Solutions;

namespace Tests;

public sealed class SolutionsTests : BunitContext
{
    [Fact]
    public void Exercise1_user_card()
    {
        var cut = Render<S01_UserCard>(p => p.Add(x => x.Name, "Ann"));
        Assert.Equal("user offline", cut.Find("article").ClassName);
        Assert.Empty(cut.FindAll("a"));

        var online = Render<S01_UserCard>(p => p
            .Add(x => x.Name, "Bob").Add(x => x.Email, "bob@example.com").Add(x => x.Online, true));
        Assert.Equal("mailto:bob@example.com", online.Find("a").GetAttribute("href"));
        Assert.Equal("user online", online.Find("article").ClassName);
    }

    [Fact]
    public void Exercise2_panel_is_hidden_without_content()
    {
        Assert.Equal("", Render<S02_Panel>(p => p.Add(x => x.Title, "T")).Markup.Trim());

        var cut = Render<S02_Panel>(p => p
            .Add(x => x.Title, "T").AddUnmatched("id", "p1").AddChildContent("<p>body</p>"));
        cut.MarkupMatches("<section id=\"p1\"><h2>T</h2><p>body</p></section>");
    }

    [Theory]
    [InlineData("Blazor and blazor", "BLAZOR", "<mark>Blazor</mark> and <mark>blazor</mark>")]
    [InlineData("a <b> c", "<b>", "a <mark>&lt;b&gt;</mark> c")]
    [InlineData("text", "", "text")]
    public void Exercise3_highlight(string text, string term, string expected)
    {
        var cut = Render<S03_Highlight>(p => p.Add(x => x.Text, text).Add(x => x.Term, term));

        cut.MarkupMatches(expected);
    }

    [Fact]
    public void Exercise4_rating()
    {
        var cut = Render<S04_Rating>(p => p.Add(x => x.Initial, 2));
        string Stars() => string.Concat(cut.FindAll("button").Select(b => b.TextContent));
        Assert.Equal("★★☆☆☆", Stars());

        cut.FindAll("button")[3].Click();

        Assert.Equal("★★★★☆", Stars());
    }
}
