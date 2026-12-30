using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Theory]
    [InlineData(-1, "invalid")]
    [InlineData(101, "invalid")]
    [InlineData(95, "A")]
    [InlineData(80, "B")]
    [InlineData(60, "C")]
    [InlineData(10, "F")]
    public void S01_grade(int score, string grade) => Assert.Equal(grade, Exercises.Grade(score));

    [Fact]
    public void S02_merge()
    {
        Assert.Equal([1, 2, 0, 3, 4], Exercises.Merge([1, 2], [3, 4]));
        Assert.Equal([0], Exercises.Merge([], []));
    }

    [Fact]
    public void S03_setter_clamps()
    {
        Assert.Equal(-273.15, new Temperature { Celsius = -500 }.Celsius);
        Assert.Equal(25, new Temperature { Celsius = 25 }.Celsius);
    }

    [Theory]
    [InlineData(new string[0], "no args")]
    [InlineData(new[] { "help" }, "help")]
    [InlineData(new[] { "add", "x" }, "add x")]
    [InlineData(new[] { "add", "x", "y", "z" }, "add x and 2 more")]
    [InlineData(new[] { "rm", "a", "--force" }, "rm (forced)")]
    [InlineData(new[] { "zzz" }, "unknown")]
    public void S04_list_patterns(string[] args, string expected) => Assert.Equal(expected, Exercises.Command(args));

    [Fact]
    public void S05_extension_members()
    {
        Assert.True("A man, a plan, a canal: Panama".IsPalindrome);
        Assert.False("hello".IsPalindrome);
        Assert.Equal("ababab", string.Repeat("ab", 3));
        Assert.Equal(2, new[] { 3, 1, 2 }.Median);
    }

    [Fact]
    public void S06_union()
    {
        Assert.Equal("ok 5", Exercises.Show(new Ok<int>(5)));
        Assert.Equal("error bad", Exercises.Show(new Error("bad")));
    }
}
