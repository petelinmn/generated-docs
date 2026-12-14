// Task 11: each problem is shown on the original code and checked on the fixed one.
using Old = Shop.Profiles;
using New = Shop.Profiles.Fixed;

public class ProfileTests
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class Store : Old.IProfileStore, New.IProfileStore
    {
        public int Loads;
        public string Name = "Ann";
        public Exception? Failure;
        public TaskCompletionSource? Gate;
        public TaskCompletionSource? SaveGate;
        public Barrier? Meet;

        private async Task<string> Read(CancellationToken ct)
        {
            Interlocked.Increment(ref Loads);
            Meet?.SignalAndWait(TimeSpan.FromSeconds(1));

            if (Gate is not null)
            {
                await Gate.Task.WaitAsync(ct);
            }

            return Failure is null ? Name : throw Failure;
        }

        async Task<Old.Profile> Old.IProfileStore.LoadAsync(int id, CancellationToken ct) =>
            new() { Id = id, Name = await Read(ct) };

        async Task<New.Profile> New.IProfileStore.LoadAsync(int id, CancellationToken ct) =>
            new() { Id = id, Name = await Read(ct) };

        private async Task Save(string name)
        {
            if (SaveGate is not null)
            {
                await SaveGate.Task;
            }

            Name = name;
        }

        Task Old.IProfileStore.SaveNameAsync(int id, string name, CancellationToken ct) => Save(name);

        Task New.IProfileStore.SaveNameAsync(int id, string name, CancellationToken ct) => Save(name);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static New.ProfileCache Fixed(Store store) => new(store, new Clock());

    [Fact]
    public async Task Two_threads_ask_at_the_same_moment()
    {
        var oldStore = new Store { Meet = new Barrier(2) };
        var old = new Old.ProfileCache(oldStore);
        await Task.WhenAll(Task.Run(() => old.GetAsync(1, Ct), Ct), Task.Run(() => old.GetAsync(1, Ct), Ct));
        Assert.Equal(2, oldStore.Loads);

        var newStore = new Store { Meet = new Barrier(2) };
        var fix = Fixed(newStore);
        await Task.WhenAll(Task.Run(() => fix.GetAsync(1, Ct), Ct), Task.Run(() => fix.GetAsync(1, Ct), Ct));
        Assert.Equal(1, newStore.Loads);
    }

    [Fact]
    public async Task First_caller_cancels()
    {
        var oldStore = new Store { Gate = new TaskCompletionSource() };
        var newStore = new Store { Gate = new TaskCompletionSource() };
        var old = new Old.ProfileCache(oldStore);
        var fix = Fixed(newStore);
        using var first = new CancellationTokenSource();

        var oldFirst = old.GetAsync(1, first.Token);
        var oldSecond = old.GetAsync(1, Ct);
        var newFirst = fix.GetAsync(1, first.Token);
        var newSecond = fix.GetAsync(1, Ct);
        first.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => oldSecond);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => newFirst);

        newStore.Gate.SetResult();
        Assert.Equal("Ann", (await newSecond).Name);
    }

    [Fact]
    public async Task Database_was_down_once()
    {
        var oldStore = new Store { Failure = new TimeoutException() };
        var newStore = new Store { Failure = new TimeoutException() };
        var old = new Old.ProfileCache(oldStore);
        var fix = Fixed(newStore);

        await Assert.ThrowsAsync<TimeoutException>(() => old.GetAsync(1, Ct));
        await Assert.ThrowsAsync<TimeoutException>(() => fix.GetAsync(1, Ct));
        oldStore.Failure = newStore.Failure = null;

        await Assert.ThrowsAsync<TimeoutException>(() => old.GetAsync(1, Ct));
        Assert.Equal("Ann", (await fix.GetAsync(1, Ct)).Name);
    }

    [Fact]
    public async Task Badge_changes_the_name_for_everyone()
    {
        var old = new Old.ProfileCache(new Store());
        var fix = Fixed(new Store());

        await old.GetForBadgeAsync(1, Ct);
        await fix.GetForBadgeAsync(1, Ct);

        Assert.Equal("ANN", (await old.GetAsync(1, Ct)).Name);
        Assert.Equal("Ann", (await fix.GetAsync(1, Ct)).Name);
    }

    [Fact]
    public async Task Read_while_the_name_is_being_saved()
    {
        var oldStore = new Store { SaveGate = new TaskCompletionSource() };
        var newStore = new Store { SaveGate = new TaskCompletionSource() };
        var old = new Old.ProfileCache(oldStore);
        var fix = Fixed(newStore);

        var oldRename = old.RenameAsync(1, "Bea", Ct);
        var newRename = fix.RenameAsync(1, "Bea", Ct);
        await old.GetAsync(1, Ct);
        await fix.GetAsync(1, Ct);
        oldStore.SaveGate.SetResult();
        newStore.SaveGate.SetResult();
        await oldRename;
        await newRename;

        Assert.Equal("Ann", (await old.GetAsync(1, Ct)).Name);
        Assert.Equal("Bea", (await fix.GetAsync(1, Ct)).Name);
    }

    [Fact]
    public async Task Change_made_by_another_application()
    {
        var oldStore = new Store();
        var newStore = new Store();
        var clock = new Clock();
        var old = new Old.ProfileCache(oldStore);
        var fix = new New.ProfileCache(newStore, clock);
        await old.GetAsync(1, Ct);
        await fix.GetAsync(1, Ct);

        oldStore.Name = newStore.Name = "Bea";
        clock.Now += TimeSpan.FromHours(1);

        Assert.Equal("Ann", (await old.GetAsync(1, Ct)).Name);
        Assert.Equal("Bea", (await fix.GetAsync(1, Ct)).Name);
    }
}
