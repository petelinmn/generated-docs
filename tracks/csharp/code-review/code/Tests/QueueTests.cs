// Task 10: each problem is shown on the original code and checked on the fixed one.
using System.Collections.Concurrent;
using System.Threading.Channels;
using Old = Shop.Email;
using New = Shop.Email.Fixed;

public class QueueTests
{
    private sealed class Sender(Func<string, Task> send) : Old.IEmailSender, New.IEmailSender
    {
        public ConcurrentQueue<string> Sent { get; } = new();

        private async Task Send(string to)
        {
            await send(to);
            Sent.Enqueue(to);
        }

        Task Old.IEmailSender.SendAsync(Old.EmailMessage message, CancellationToken ct) => Send(message.To);

        Task New.IEmailSender.SendAsync(New.EmailMessage message, CancellationToken ct) => Send(message.To);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Sender Instant() => new(_ => Task.CompletedTask);

    private static Task Soon(Task task) => task.WaitAsync(TimeSpan.FromSeconds(5), Ct);

    private static async Task WaitFor(Func<bool> condition)
    {
        for (var i = 0; i < 500 && !condition(); i++)
        {
            await Task.Delay(10, Ct);
        }
    }

    [Fact]
    public async Task The_101st_message()
    {
        var oldSender = Instant();
        var old = new Old.EmailQueue(oldSender);

        for (var i = 1; i <= 101; i++)
        {
            old.Enqueue(new($"{i}", "s"));
        }

        old.Start(Ct);
        await Soon(old.StopAsync(Ct));
        await WaitFor(() => oldSender.Sent.Count >= 100);
        await Task.Delay(100, Ct);
        Assert.Equal(100, oldSender.Sent.Count);

        var newSender = Instant();
        var fix = new New.EmailQueue(newSender);
        for (var i = 1; i <= 100; i++)
        {
            await fix.EnqueueAsync(new($"{i}", "s"), Ct);
        }

        var last = fix.EnqueueAsync(new("101", "s"), Ct).AsTask();
        Assert.False(last.IsCompleted);

        fix.Start(Ct);
        await Soon(last);
        await Soon(fix.StopAsync(Ct));
        Assert.Equal(101, newSender.Sent.Count);
    }

    [Fact]
    public async Task Stop_while_a_message_is_being_sent()
    {
        var release = new TaskCompletionSource();
        var oldSender = new Sender(_ => release.Task);
        var newSender = new Sender(_ => release.Task);

        var old = new Old.EmailQueue(oldSender);
        old.Enqueue(new("a", "s"));
        old.Start(Ct);

        var fix = new New.EmailQueue(newSender);
        await fix.EnqueueAsync(new("a", "s"), Ct);
        fix.Start(Ct);

        await Soon(old.StopAsync(Ct));
        Assert.Empty(oldSender.Sent);

        var stop = fix.StopAsync(Ct);
        await Task.Delay(200, Ct);
        Assert.False(stop.IsCompleted);

        release.SetResult();
        await Soon(stop);
        Assert.Single(newSender.Sent);
    }

    [Fact]
    public async Task One_message_fails()
    {
        static Sender Failing() => new(to => to == "bad"
            ? Task.FromException(new InvalidOperationException("rejected"))
            : Task.CompletedTask);

        var oldSender = Failing();
        var old = new Old.EmailQueue(oldSender);
        old.Enqueue(new("bad", "s"));
        old.Enqueue(new("good", "s"));
        old.Start(Ct);
        await Soon(old.StopAsync(Ct));
        await Task.Delay(200, Ct);
        Assert.Empty(oldSender.Sent);

        var newSender = Failing();
        var fix = new New.EmailQueue(newSender);
        await fix.EnqueueAsync(new("bad", "s"), Ct);
        await fix.EnqueueAsync(new("good", "s"), Ct);
        fix.Start(Ct);
        await Soon(fix.StopAsync(Ct));
        Assert.Equal(["good"], newSender.Sent);
        Assert.Equal(1, fix.FailedCount);
    }

    [Fact]
    public async Task Message_after_the_stop()
    {
        var old = new Old.EmailQueue(Instant());
        old.Start(Ct);
        await Soon(old.StopAsync(Ct));
        old.Enqueue(new("late", "s"));

        var fix = new New.EmailQueue(Instant());
        fix.Start(Ct);
        await Soon(fix.StopAsync(Ct));
        await Assert.ThrowsAsync<ChannelClosedException>(() => fix.EnqueueAsync(new("late", "s"), Ct).AsTask());
    }

    [Fact]
    public async Task Time_limit_for_the_stop()
    {
        var sender = new Sender(_ => new TaskCompletionSource().Task);
        var fix = new New.EmailQueue(sender);
        await fix.EnqueueAsync(new("stuck", "s"), Ct);
        fix.Start(Ct);
        using var limit = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fix.StopAsync(limit.Token));
    }
}
