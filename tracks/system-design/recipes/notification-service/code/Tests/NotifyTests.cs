using Microsoft.Extensions.Time.Testing;
using Notify.Examples;
using Notify.Solutions;

namespace Notify.Tests;

public class DedupTests
{
    [Fact]
    public void Same_key_is_accepted_once()
    {
        var intake = new Intake();

        Assert.Equal(Intake.Result.Accepted, intake.Submit(new("order-1", "ann", "paid")));
        Assert.Equal(Intake.Result.Duplicate, intake.Submit(new("order-1", "ann", "paid")));
        Assert.Equal(1, intake.Queue.Count);
    }

    [Fact]
    public void A_rejected_request_can_be_retried()
    {
        var intake = new Intake();
        for (var i = 0; i < 1_000; i++) intake.Submit(new($"k{i}", "u", "t"));

        Assert.Equal(Intake.Result.Busy, intake.Submit(new("late", "u", "t")));
        Assert.True(intake.Queue.TryRead(out _));
        Assert.Equal(Intake.Result.Accepted, intake.Submit(new("late", "u", "t")));
    }
}

public class RetryTests
{
    private static readonly Notification Sample = new("k", "ann", "hi");

    [Fact]
    public async Task Transient_errors_are_retried_with_growing_delays()
    {
        var clock = new FakeTimeProvider();
        var calls = new List<DateTimeOffset>();
        var sender = new Sender((_, _) =>
        {
            calls.Add(clock.GetUtcNow());
            return calls.Count < 3 ? throw new TransientException("busy") : Task.CompletedTask;
        }, clock);

        var sending = sender.SendAsync(Sample, TestContext.Current.CancellationToken);
        clock.Advance(TimeSpan.FromSeconds(1));
        await WaitUntil(() => calls.Count == 2);
        clock.Advance(TimeSpan.FromSeconds(2));

        Assert.True(await sending);
        Assert.Equal([1.0, 2.0], [(calls[1] - calls[0]).TotalSeconds, (calls[2] - calls[1]).TotalSeconds]);
    }

    [Fact]
    public async Task A_permanent_error_goes_to_dead_letters_at_once()
    {
        var calls = 0;
        var sender = new Sender((_, _) => { calls++; throw new ArgumentException("bad address"); }, TimeProvider.System);

        Assert.False(await sender.SendAsync(Sample, TestContext.Current.CancellationToken));
        Assert.Equal(1, calls);
        Assert.Equal("bad address", Assert.Single(sender.DeadLetters).Reason);
    }

    [Fact]
    public async Task Attempts_are_limited()
    {
        var calls = 0;
        var sender = new Sender((_, _) => { calls++; throw new TransientException("down"); }, TimeProvider.System, maxAttempts: 1);

        Assert.False(await sender.SendAsync(Sample, TestContext.Current.CancellationToken));
        Assert.Equal(1, calls);
        Assert.Single(sender.DeadLetters);
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        while (!condition()) await Task.Yield();
    }
}

public class PolicyTests
{
    private static readonly Preferences Quiet = new(true, new(22, 0), new(8, 0));

    private static Notification Marketing(int i) => new($"m{i}", "ann", "sale", Priority.Marketing);

    private static Policy At(int hour, int perDay = 2) =>
        new(new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, hour, 0, 0, TimeSpan.Zero)), perDay);

    [Theory]
    [InlineData(23, Decision.Defer)]
    [InlineData(3, Decision.Defer)]
    [InlineData(12, Decision.Send)]
    public void Quiet_hours_cross_midnight(int hour, Decision expected) =>
        Assert.Equal(expected, At(hour).Decide(Marketing(1), Quiet));

    [Fact]
    public void Login_code_ignores_preferences() =>
        Assert.Equal(Decision.Send, At(3).Decide(new("otp", "ann", "123"), Quiet with { MarketingAllowed = false }));

    [Fact]
    public void Marketing_is_limited_per_day()
    {
        var policy = At(12);
        var decisions = Enumerable.Range(1, 3).Select(i => policy.Decide(Marketing(i), Quiet)).ToList();

        Assert.Equal([Decision.Send, Decision.Send, Decision.Drop], decisions);
    }
}

public class PriorityTests
{
    [Fact]
    public void Urgent_goes_first_without_starving_the_rest()
    {
        var queues = new PriorityQueues(transactionalShare: 2);
        queues.Add(new("m1", "u", "", Priority.Marketing));
        for (var i = 1; i <= 4; i++) queues.Add(new($"t{i}", "u", ""));

        var order = new List<string>();
        while (queues.TryTake(out var next)) order.Add(next!.Key);

        Assert.Equal(["t1", "t2", "m1", "t3", "t4"], order);
    }
}

public class SolutionsTests
{
    [Fact]
    public void Digest_groups_by_user()
    {
        var digest = Exercises.Digest([new("1", "ann", "a"), new("2", "ann", "b"), new("3", "bob", "c")]);

        Assert.Equal("2 new notifications", digest["ann"]);
        Assert.Equal("c", digest["bob"]);
    }

    [Fact]
    public void Jitter_stays_within_the_ceiling()
    {
        var random = new Random(1);
        for (var attempt = 1; attempt < 20; attempt++)
        {
            var delay = Exercises.Jittered(attempt, TimeSpan.FromSeconds(30), random);
            Assert.InRange(delay.TotalSeconds, 0, Math.Min(30, Math.Pow(2, attempt - 1)));
        }
    }

    [Fact]
    public void Worker_estimate() =>
        Assert.Equal(300, Exercises.WorkersNeeded(1_000, TimeSpan.FromMilliseconds(200)));
}

public class QuietHoursTests
{
    private static readonly TimeZoneInfo Berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

    private static DateTimeOffset Utc(int month, int day, int hour, int minute = 0) =>
        new(2026, month, day, hour, minute, 0, TimeSpan.Zero);

    private static DateTimeOffset Next(DateTimeOffset now, int from = 22, int to = 8) =>
        QuietHours.NextAllowed(now, Berlin, new(from, 0), new(to, 0));

    [Fact]
    public void Outside_the_range_the_message_goes_now()
    {
        Assert.Equal(Utc(1, 10, 12), Next(Utc(1, 10, 12)));
    }

    [Fact]
    public void The_end_of_the_range_is_in_the_users_zone()
    {
        Assert.Equal(Utc(1, 11, 7), Next(Utc(1, 10, 22)));   // winter: UTC+1
        Assert.Equal(Utc(7, 11, 6), Next(Utc(7, 10, 22)));   // summer: UTC+2
    }

    [Fact]
    public void An_end_that_does_not_exist_moves_forward()
    {
        // 29 March 2026: in Berlin the clocks jump from 02:00 to 03:00.
        var next = Next(Utc(3, 29, 0, 30), from: 22, to: 2);

        Assert.Equal(Utc(3, 29, 1), next);
    }
}
