using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Theory]
    [InlineData("  hello   big world ", 3)]
    [InlineData("", 0)]
    [InlineData("   ", 0)]
    public void S01_count_words(string text, int count) => Assert.Equal(count, Exercises.CountWords(text));

    [Theory]
    [InlineData("1, 2,3 ,,4", 10)]
    [InlineData("", 0)]
    public void S02_sum_csv(string csv, int sum) => Assert.Equal(sum, Exercises.SumCsv(csv));

    [Theory]
    [InlineData("A man, a plan, a canal: Panama", true)]
    [InlineData("hello", false)]
    [InlineData("", true)]
    public void S03_palindrome(string text, bool expected) => Assert.Equal(expected, Exercises.IsPalindrome(text));

    [Fact]
    public void S04_hex() => Assert.Equal("000fff10", Exercises.ToHex([0, 15, 255, 16]));

    [Fact]
    public void S05_lines_and_key_value()
    {
        var lines = new List<string>();
        foreach (var line in new LineReader("a\nbb\r\nccc")) lines.Add(line.ToString());
        Assert.Equal(["a", "bb", "ccc"], lines);

        Assert.True(Exercises.TryParseKv("key = value", out var key, out var value));
        Assert.Equal(("key", "value"), (key.ToString(), value.ToString()));
        Assert.False(Exercises.TryParseKv("novalue", out _, out _));
    }
}
