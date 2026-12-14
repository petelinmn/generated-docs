// Task 07: each problem is shown on the original code and checked on the fixed one.
using System.Globalization;
using Old = Shop.Export;
using New = Shop.Export.Fixed;

public sealed class ExportTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("review07-").FullName;
    private readonly string _exports;

    public ExportTests() => _exports = Directory.CreateDirectory(Path.Combine(_root, "exports")).FullName;

    public void Dispose()
    {
        // The original code leaves files open; finalizers of the streams release them.
        GC.Collect();
        GC.WaitForPendingFinalizers();

        try
        {
            Directory.Delete(_root, recursive: true);
        }
        catch (IOException)
        {
        }
    }

    private sealed class Source(Func<(int Id, string Customer, decimal Total)[]> rows)
        : Old.IOrderSource, New.IOrderSource
    {
        Task<IReadOnlyList<Old.OrderRow>> Old.IOrderSource.LoadAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Old.OrderRow>>(
                rows().Select(r => new Old.OrderRow(r.Id, r.Customer, r.Total)).ToList());

        Task<IReadOnlyList<New.OrderRow>> New.IOrderSource.LoadAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<New.OrderRow>>(
                rows().Select(r => new New.OrderRow(r.Id, r.Customer, r.Total)).ToList());
    }

    private static Source One(string customer = "Ann", decimal total = 10m) => new(() => [(1, customer, total)]);

    private static Source Broken() => new(() => throw new InvalidOperationException("database is down"));

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string ReadShared(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [Fact]
    public async Task The_end_of_the_file()
    {
        var old = await new Old.OrderExporter(One(), _exports).ExportAsync("old.csv", Ct);
        var fix = await new New.OrderExporter(One(), _exports).ExportAsync("new.csv", Ct);

        // Nothing has been flushed yet: the whole text is still in the writer's buffer.
        Assert.Equal("", ReadShared(old));
        Assert.Contains("1;Ann;10", ReadShared(fix));
    }

    [Fact]
    public async Task Failure_while_loading()
    {
        var path = Path.Combine(_exports, "orders.csv");
        await File.WriteAllTextAsync(path, "yesterday's data", Ct);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => new New.OrderExporter(Broken(), _exports).ExportAsync("orders.csv", Ct));
        Assert.Equal("yesterday's data", await File.ReadAllTextAsync(path, Ct));

        await Assert.ThrowsAnyAsync<Exception>(
            () => new Old.OrderExporter(Broken(), _exports).ExportAsync("orders.csv", Ct));
        Assert.Equal("", ReadShared(path));
    }

    [Fact]
    public async Task Name_that_leads_out_of_the_directory()
    {
        var old = await new Old.OrderExporter(One(), _exports).ExportAsync("../escaped.csv", Ct);
        Assert.True(File.Exists(Path.Combine(_root, "escaped.csv")));

        await Assert.ThrowsAsync<ArgumentException>(
            () => new New.OrderExporter(One(), _exports).ExportAsync("../escaped.csv", Ct));
    }

    [Fact]
    public async Task Separator_inside_a_value_and_a_server_culture()
    {
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");

        // Enough rows to make the original writer flush at least the beginning of the file.
        var source = new Source(() => Enumerable.Range(1, 2000).Select(i => (i, "Smith; John", 10.5m)).ToArray());

        var old = ReadShared(await new Old.OrderExporter(source, _exports).ExportAsync("old.csv", Ct));
        var fix = await File.ReadAllTextAsync(
            await new New.OrderExporter(source, _exports).ExportAsync("new.csv", Ct), Ct);

        Assert.Contains("1;Smith; John;10,5", old);
        Assert.DoesNotContain("2000;", old);
        Assert.Contains("1;\"Smith; John\";10.5", fix);
        Assert.Contains("2000;", fix);
    }

    private sealed class SlowSource : Old.IOrderSource, New.IOrderSource
    {
        private readonly TaskCompletionSource<IReadOnlyList<Old.OrderRow>> _old = new();
        private readonly TaskCompletionSource<IReadOnlyList<New.OrderRow>> _new = new();

        Task<IReadOnlyList<Old.OrderRow>> Old.IOrderSource.LoadAsync(CancellationToken ct) => _old.Task;

        Task<IReadOnlyList<New.OrderRow>> New.IOrderSource.LoadAsync(CancellationToken ct) => _new.Task;

        public void Release()
        {
            _old.SetResult([]);
            _new.SetResult([]);
        }
    }

    [Fact]
    public void Thread_while_the_data_is_loading()
    {
        var source = new SlowSource();
        var old = new Thread(() => _ = new Old.OrderExporter(source, _exports).ExportAsync("old.csv"));
        var fix = new Thread(() => _ = new New.OrderExporter(source, _exports).ExportAsync("new.csv"));

        old.Start();
        fix.Start();

        // An async method gives the thread back; .Result keeps it until the data arrives.
        Assert.True(fix.Join(TimeSpan.FromSeconds(5)));
        Assert.False(old.Join(TimeSpan.FromMilliseconds(300)));

        source.Release();
        Assert.True(old.Join(TimeSpan.FromSeconds(5)));
    }
}
