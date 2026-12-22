using System.Collections;
using System.Globalization;

namespace Examples;

public static class Catalog
{
    #region hierarchy
    // The chain of base types, from the exception up to System.Exception.
    public static string Chain(Type type)
    {
        var names = new List<string>();
        for (var t = type; t is not null; t = t.BaseType) names.Add(t.Name);
        return string.Join(" > ", names.TakeWhile(n => n != "Object"));
    }

    public static string[] Hierarchies() =>
    [
        Chain(typeof(ArgumentNullException)),
        Chain(typeof(FileNotFoundException)),
        Chain(typeof(ObjectDisposedException)),
        Chain(typeof(TaskCanceledException)),
        Chain(typeof(KeyNotFoundException)),
        Chain(typeof(OverflowException)),
    ];
    #endregion

    #region causes
    // What really throws: the exception type name for each everyday mistake.
    public static (string Mistake, string Type)[] Causes()
    {
        string? text = null;
        int[] array = new int[2];
        var list = new List<int> { 1 };
        var dict = new Dictionary<string, int>();
        object boxed = "text";
        int zero = 0, index = 5;
        object[] strings = new string[1];
        int? none = null;

        return
        [
            Throws("text.Length on null", () => text!.Length),
            Throws("array[5]", () => array[index]),
            Throws("list[5]", () => list[index]),
            Throws("dict[\"x\"]", () => dict["x"]),
            Throws("int.Parse(\"x\")", () => int.Parse("x", CultureInfo.InvariantCulture)),
            Throws("int.Parse(\"99999999999\")", () => int.Parse("99999999999", CultureInfo.InvariantCulture)),
            Throws("(int)boxed string", () => (int)boxed),
            Throws("1 / zero", () => 1 / zero),
            Throws("checked(int.MaxValue + 1)", () => checked(int.MaxValue + index - 4)),
            Throws("new int[-1]", () => new int[index - 6].Length),
            Throws("strings[0] = 1", () => { strings[0] = 1; return 0; }),
            Throws("none.Value", () => none!.Value),
            Throws("Enumerable.Empty<int>().First()", () => Enumerable.Empty<int>().First()),
            Throws("Stack<int>().Pop()", () => new Stack<int>().Pop()),
            Throws("\"abc\".Substring(5)", () => "abc".Substring(index).Length),
            Throws("Guid.Parse(\"x\")", () => Guid.Parse("x").GetHashCode()),
            Throws("Enum.Parse<DayOfWeek>(\"Funday\")", () => (int)Enum.Parse<DayOfWeek>("Funday")),
            Throws("new Uri(\"not a uri\")", () => new Uri("not a uri").Port),
            Throws("foreach + list.Add", () => { foreach (var x in list) list.Add(x); return 0; }),
            Throws("new byte[int.MaxValue]", () => new byte[int.MaxValue].Length),
        ];

        static (string, string) Throws<T>(string mistake, Func<T> action)
        {
            try { action(); return (mistake, "no exception"); }
            catch (Exception e) { return (mistake, e.GetType().Name); }
        }
    }
    #endregion

    #region io
    // File system failures: which type for which situation.
    public static string[] IoFailures()
    {
        var missing = Path.Combine(Path.GetTempPath(), "learn-08a-" + Guid.NewGuid().ToString("N"));
        string Name(Action a)
        {
            try { a(); return "no exception"; }
            catch (Exception e) { return e.GetType().Name; }
        }

        var folder = Directory.CreateDirectory(missing);
        try
        {
            return
            [
                Name(() => File.ReadAllText(Path.Combine(missing, "a.txt"))),                     // file absent
                Name(() => File.ReadAllText(Path.Combine(missing, "no-dir", "a.txt"))),           // folder absent
                Name(() => File.ReadAllText(missing)),                                            // a directory, not a file
                Name(() => File.ReadAllText("bad\0name")),                                        // invalid path
                Name(() => { var p = Path.Combine(missing, "x"); File.WriteAllText(p, ""); new FileStream(p, FileMode.CreateNew).Dispose(); }),   // already exists
            ];
        }
        finally { folder.Delete(true); }
    }
    #endregion
}
