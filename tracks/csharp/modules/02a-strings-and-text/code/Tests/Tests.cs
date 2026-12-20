using System.Globalization;
using System.Text;
using Examples;
using Solutions;

namespace Tests;

public class BasicsTests
{
    [Fact]
    public void Strings_are_immutable() => Assert.Equal(("hello", "HELLO"), StringBasics.Immutability());

    [Fact]
    public void Literal_kinds()
    {
        string[] l = StringBasics.Literals();
        Assert.Equal("C:\\temp\\new", l[0]);
        Assert.Equal("{\"name\": \"Ann\", \"tags\": [\"a\", \"b\"]}", l[1]);
        Assert.Equal("{\"id\": 7}", l[2]);
    }

    [Fact]
    public void Utf8_literal_counts_bytes() => Assert.Equal(12, StringBasics.Utf8Literal());

    [Theory]
    [InlineData(null, true, true)]
    [InlineData("", true, true)]
    [InlineData("  ", false, true)]
    [InlineData("a", false, false)]
    public void Empty_checks(string? s, bool empty, bool white) => Assert.Equal([empty, white], StringBasics.EmptyChecks(s));
}

public class BuildingTests
{
    [Fact]
    public void Concat_loop_and_builder_agree() => Assert.Equal(new string('x', 100), Building.ConcatLoop(100));

    [Fact]
    public void Csv_is_built() => Assert.Equal("name,qty\na,1\nb,2\n", Building.Csv([("a", 1), ("b", 2)]));

    [Fact]
    public void Join() => Assert.Equal("a, b, c", Building.JoinTags(["a", "b", "c"]));

    [Fact]
    public void Mask_keeps_last_four() => Assert.Equal("************5678", Building.Mask("1234567812345678"));

    [Fact]
    public void Builder_interpolation() => Assert.Equal("ann: 3 items", Building.Report("ann", 3));

    [Fact]
    public void Invariant_interpolation_ignores_current_culture()
    {
        using var _ = new CultureScope("ru-RU");
        Assert.Equal("value=1.50", Building.Invariant(1.5));
        Assert.Equal("1,5", $"{1.5}"); // plain interpolation uses the current culture
    }
}

public class ComparisonTests
{
    [Fact]
    public void Sharp_s_is_never_SS() => Assert.Equal([false, false, false], Comparison.Equality());

    [Fact]
    public void Turkish_I()
    {
        var (upper, culture, ordinal) = Comparison.Turkish();
        Assert.Equal("F\u0130LE", upper);
        Assert.False(culture);
        Assert.True(ordinal);
    }

    [Fact]
    public void Distinct_ignore_case() => Assert.Equal(4, Comparison.CountDistinctIgnoreCase(["a", "A", "b", "ß", "SS", "ss"]));

    [Fact]
    public void Ordinal_and_culture_sort_differ()
    {
        var (ordinal, culture) = Comparison.Sort(["b", "B", "a", "A", "_x", "10", "9"]);
        Assert.Equal(["10", "9", "A", "B", "_x", "a", "b"], ordinal);
        Assert.Equal(["_x", "10", "9", "a", "A", "b", "B"], culture);
    }

    [Fact]
    public void Numeric_ordering() => Assert.Equal(["file1", "File2", "file9", "file10"], Comparison.NaturalSort(["file10", "file9", "file1", "File2"]));

    [Fact]
    public void IndexOf_string_is_linguistic_but_Contains_is_ordinal()
    {
        string s = "a\u00ADb"; // soft hyphen is ignorable linguistically
        Assert.Equal(0, s.IndexOf("ab", StringComparison.InvariantCulture));
        bool contains = s.Contains("ab"); // ordinal
        Assert.False(contains);
        Assert.Equal(0, "abc".IndexOf("\0", StringComparison.InvariantCulture));
        Assert.Equal(-1, "abc".IndexOf("\0", StringComparison.Ordinal));
    }

    [Fact]
    public void Turkish_culture_breaks_dot_parsing()
    {
        using var _ = new CultureScope("tr-TR");
        Assert.True(double.TryParse("1.5", out double d));
        Assert.Equal(15, d); // '.' is the group separator in tr-TR
    }
}

public class SearchingTests
{
    [Fact]
    public void Search_methods() => Assert.Equal([true, 9, true, 19], Searching.Search("WARN disk: error on sda"));

    [Fact]
    public void Split_options() => Assert.Equal(["a", "b", "c"], Searching.SplitClean(" a, ,b ,, c "));

    [Fact]
    public void Split_keeps_empty_entries_by_default() => Assert.Equal(["a", "", "b"], "a,,b".Split(','));

    [Fact]
    public void Search_values()
    {
        Assert.Equal(7, Searching.FirstVowel("rhythm and"));
        Assert.True(Searching.HasBanned("This is SPAM!"));
        Assert.False(Searching.HasBanned("clean"));
    }

    [Fact]
    public void Span_split_does_not_allocate()
    {
        Searching.SumCsv("1,2");
        long before = GC.GetAllocatedBytesForCurrentThread();
        int sum = Searching.SumCsv("1,22,333");
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
        Assert.Equal(356, sum);
    }

    [Fact]
    public void Lines_cover_all_newlines() => Assert.Equal(4, Searching.CountNonEmptyLines("a\r\nb\n\n  \rc\u2028d"));
}

public class UnicodeTests
{
    [Fact]
    public void Four_kinds_of_length() => Assert.Equal((6, 4, 2, 11), UnicodeText.Lengths("e\u0301\U0001F44D\U0001F3FD"));

    [Fact]
    public void Naive_reverse_breaks_surrogates()
    {
        string r = UnicodeText.ReverseNaive("a\U0001F44D");
        Assert.False(char.IsSurrogatePair(r[0], r[1]));
        Assert.True(char.IsLowSurrogate(r[0]));
    }

    [Fact]
    public void Runes() => Assert.Equal(
        ["U+0061 LowercaseLetter utf16=1 utf8=1", "U+20AC CurrencySymbol utf16=1 utf8=3", "U+1F600 OtherSymbol utf16=2 utf8=4"],
        UnicodeText.Describe("a€\U0001F600"));

    [Fact]
    public void Normalization() => Assert.Equal([false, true, true], UnicodeText.Normalization());

    [Fact]
    public void IsDigit_accepts_non_ascii_digits() => Assert.Equal((false, true, false), UnicodeText.Categories('\u0663'));
}

public class EncodingTests
{
    [Fact]
    public void Byte_counts() => Assert.Equal((6, 10, 5, "na?ve"), Encodings.Encode("naïve"));

    [Fact]
    public void Encoding_UTF8_writes_a_bom()
    {
        string path = Path.Combine(Path.GetTempPath(), $"learn-bom-{Environment.ProcessId}.txt");
        try { Assert.Equal((2, 5, 2), Encodings.Bom(path)); }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Invalid_bytes()
    {
        var (lenient, strict) = Encodings.Decode([0x68, 0xFF, 0x69]);
        Assert.Equal("h\uFFFDi", lenient);
        Assert.Equal("DecoderFallbackException", strict);
    }

    [Fact]
    public void Binary_as_text() => Assert.Equal(["+/8B", "-_8B", "FBFF01", "fbff01"], Encodings.BinaryAsText([0xFB, 0xFF, 0x01]));

    [Fact]
    public void Ascii_helpers() => Assert.Equal((true, "hello", true), Encodings.AsciiHelpers("HeLLo"));
}

public class FormattingTests
{
    [Fact]
    public void Format_strings() => Assert.Equal(
        ["1,234.50", "1\u00A0234,50", "1\u00A0234,50 ₽", "00042", "002A", "|ab    |    42|", "1234.5;25.6 %"],
        Formatting.Formats(1234.5m, 42));

    [Fact]
    public void Dates() => Assert.Equal(
        ["2026-03-07T14:05:09.0000000Z", "2026-03-07 14:05", "3/7/2026", "07.03.2026"],
        Formatting.Dates(new DateTime(2026, 3, 7, 14, 5, 9, DateTimeKind.Utc)));

    [Fact]
    public void Composite_format() => Assert.Equal("Hello, Ann! You have 3 new messages.", Formatting.Greet("Ann", 3));

    [Fact]
    public void Try_write() => Assert.Equal("000042|25.6 %", Formatting.Pack(42, 0.256));

    [Fact]
    public void Parse() => Assert.Equal((1.5, 1.5, false, true), Formatting.Parse());

    [Fact]
    public void Utf8_number() => Assert.Equal("-123"u8.ToArray(), Formatting.Utf8Number(-123));
}

public class RegexTests
{
    [Fact]
    public void Generated_regex_groups()
    {
        Assert.Equal((2026, 3, 7), RegexExamples.ParseDate("2026-03-07"));
        Assert.Null(RegexExamples.ParseDate("2026-3-7"));
    }

    [Fact]
    public void Enumerate_matches() => Assert.Equal((3, 9), RegexExamples.Words("Hello, wonderful world!"));

    [Fact]
    public void Replace()
    {
        Assert.Equal("a b c", RegexExamples.Collapse("  a   b \t c  "));
        Assert.Equal("Hi Ann, {missing}!", RegexExamples.Fill("Hi {name}, {missing}!", new Dictionary<string, string> { ["name"] = "Ann" }));
    }

    [Fact]
    public void Backslash_d_matches_unicode_digits() => Assert.Equal((true, false), RegexExamples.Digits("\u0661\u0662\u0663"));

    [Fact]
    public void Backtracking_times_out_but_non_backtracking_does_not()
    {
        string input = new string('a', 26) + "!";
        Assert.Equal("timeout", RegexExamples.Backtracking(input));
        Assert.False(RegexExamples.NonBacktracking(input));
    }

    [Fact]
    public void Escape_user_input()
    {
        Assert.True(RegexExamples.ContainsLiteral("1+1=2", "1+1"));
        bool raw = System.Text.RegularExpressions.Regex.IsMatch("1+1=2", "1+1");
        Assert.False(raw);
    }
}

public class ZeroAllocTests
{
    [Fact]
    public void Parse_port_without_substring()
    {
        ZeroAlloc.ParsePort("h:1");
        long before = GC.GetAllocatedBytesForCurrentThread();
        int port = ZeroAlloc.ParsePort("localhost:8080");
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
        Assert.Equal(8080, port);
    }

    [Fact]
    public void Word_frequency_keeps_first_spelling()
    {
        var f = ZeroAlloc.WordFrequency("The cat. the dog! THE end");
        Assert.Equal(3, f["the"]);
        Assert.Equal("The", f.Keys.First());
        Assert.Equal(4, f.Count);
    }

    [Theory]
    [InlineData("A man, a plan, a canal: Panama", true)]
    [InlineData("abc", false)]
    public void Palindrome(string s, bool expected) => Assert.Equal(expected, ZeroAlloc.IsPalindrome(s));
}

public class EscapingTests
{
    [Fact]
    public void Escapes() => Assert.Equal(
        ["a%20b%26%3Cc%3E%22%C3%A9%27", "a+b%26%3Cc%3E%22%C3%A9%27", "a b&amp;&lt;c&gt;&quot;&#233;&#39;",
         "a b&amp;&lt;c&gt;&quot;&#xE9;&#x27;", "a b\\u0026\\u003Cc\\u003E\\u0022\\u00E9\\u0027"],
        Escaping.Escape("a b&<c>\"é'"));
}

public class InternalsTests
{
    [Fact]
    public void String_has_length_and_first_char() => Assert.Equal(["Int32 _stringLength", "Char _firstChar"], Internals.Fields(typeof(string)));

    [Fact]
    public void Builder_is_a_linked_list_of_chunks() =>
        Assert.Contains("StringBuilder m_ChunkPrevious", Internals.Fields(typeof(StringBuilder)));

    [Theory]
    [InlineData(1, 24)]
    [InlineData(3, 32)]
    [InlineData(10, 48)]
    [InlineData(100, 224)]
    public void String_size(int n, long bytes) => Assert.Equal(bytes, Internals.StringSize(n));

    [Fact]
    public void Empty_string_is_not_allocated() => Assert.Equal(0, Internals.StringSize(0));

    [Fact]
    public void Interning() => Assert.Equal((true, false, true), Internals.Interning("hel"));

    [Theory]
    [InlineData(16, 1, 16)]
    [InlineData(17, 2, 32)]
    [InlineData(100, 4, 128)]
    public void Chunks(int appends, int chunks, int capacity) => Assert.Equal((chunks, capacity), Internals.Chunks(appends));

    [Fact]
    public void Hash_with_comparison() => Assert.True(Internals.HashIgnoresCase());
}

public class SolutionsTests
{
    [Theory]
    [InlineData("Crème Brûlée — 2024!", "creme-brulee-2024")]
    [InlineData("  Hello,   World  ", "hello-world")]
    [InlineData("C# 15 & .NET 11", "c-15-net-11")]
    public void Slug_make(string title, string slug) => Assert.Equal(slug, Slug.Make(title));

    [Fact]
    public void Slug_ignores_current_culture()
    {
        using var _ = new CultureScope("tr-TR");
        Assert.Equal("file-id", Slug.Make("FILE ID"));
    }

    [Fact]
    public void Reverse_graphemes()
    {
        Assert.Equal("\U0001F44D\U0001F3FDe\u0301a", TextElements.Reverse("ae\u0301\U0001F44D\U0001F3FD"));
        Assert.Equal("", TextElements.Reverse(""));
    }

    [Fact]
    public void Truncate_graphemes() => Assert.Equal("ae\u0301", TextElements.Truncate("ae\u0301\U0001F44D\U0001F3FD", 2));

    [Theory]
    [InlineData("héllo", 2, "h")]
    [InlineData("héllo", 3, "hé")]
    [InlineData("a\U0001F600", 4, "a")]
    [InlineData("a\U0001F600", 5, "a\U0001F600")]
    [InlineData("abc", 0, "")]
    public void Utf8_truncate(string s, int max, string expected)
    {
        string r = Utf8Text.TruncateToBytes(s, max);
        Assert.Equal(expected, r);
        Assert.True(Encoding.UTF8.GetByteCount(r) <= max);
    }

    [Fact]
    public void Key_value_parse_without_allocations()
    {
        KeyValue.TryGetInt("x=1", "x", out _);
        long before = GC.GetAllocatedBytesForCurrentThread();
        bool ok = KeyValue.TryGetInt("a=1; B = 22 ;c=3", "b", out int v);
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
        Assert.True(ok);
        Assert.Equal(22, v);
        Assert.False(KeyValue.TryGetInt("a=1", "z", out _));
        Assert.False(KeyValue.TryGetInt("a=x", "a", out _));
    }

    [Fact]
    public void Top_words() => Assert.Equal(
        [("the", 3), ("cat", 2), ("a", 1)],
        WordStats.Top("the cat, The CAT; the... a dog", 3));

    [Fact]
    public void Template_renders()
    {
        var values = new Dictionary<string, object?> { ["name"] = "Ann", ["price"] = 3.5, ["none"] = null };
        Assert.Equal("Ann pays 3.50 {literal} []", MiniTemplate.Render("{name} pays {price:F2} {{literal}} [{none}]", values));
    }

    [Fact]
    public void Template_errors()
    {
        var values = new Dictionary<string, object?>();
        Assert.Throws<KeyNotFoundException>(() => MiniTemplate.Render("{x}", values));
        Assert.Throws<FormatException>(() => MiniTemplate.Render("a } b", values));
        Assert.Throws<FormatException>(() => MiniTemplate.Render("{oops", values));
    }
}

// Switches CurrentCulture for one test and restores it.
internal sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _old = CultureInfo.CurrentCulture;
    public CultureScope(string name) => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
    public void Dispose() => CultureInfo.CurrentCulture = _old;
}
