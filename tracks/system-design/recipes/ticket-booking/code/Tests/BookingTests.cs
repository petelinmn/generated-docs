using Booking.Examples;
using Booking.Solutions;
using Microsoft.Extensions.Time.Testing;

namespace Booking.Tests;

public class HoldTests
{
    private readonly FakeTimeProvider _clock = new();
    private SeatMap Map() => new(_clock, TimeSpan.FromMinutes(10));

    [Fact]
    public async Task Only_one_of_many_buyers_gets_the_last_seat()
    {
        var map = Map();

        var results = await Task.WhenAll(Enumerable.Range(0, 100)
            .Select(i => Task.Run(() => map.TryHold($"u{i}", "A1"), TestContext.Current.CancellationToken)));

        Assert.Equal(1, results.Count(won => won));
    }

    [Fact]
    public void Several_seats_are_all_or_nothing()
    {
        var map = Map();
        map.TryHold("bob", "A2");

        Assert.False(map.TryHold("ann", "A1", "A2"));
        Assert.True(map.TryHold("cat", "A1"));
    }

    [Fact]
    public void An_expired_hold_cannot_be_confirmed_and_frees_the_seat()
    {
        var map = Map();
        map.TryHold("ann", "A1");
        _clock.Advance(TimeSpan.FromMinutes(10));

        Assert.False(map.TryConfirm("ann", "A1"));
        Assert.True(map.TryHold("bob", "A1"));
    }

    [Fact]
    public void A_sold_seat_stays_sold()
    {
        var map = Map();
        map.TryHold("ann", "A1");
        Assert.True(map.TryConfirm("ann", "A1"));
        _clock.Advance(TimeSpan.FromDays(1));

        Assert.False(map.TryHold("bob", "A1"));
        Assert.False(map.TryHold("ann", "A1"));
    }
}

public class OptimisticTests
{
    [Fact]
    public void A_stale_write_is_rejected()
    {
        var store = new StockStore(5);
        var stale = store.Read();
        store.TryBuy(1);

        Assert.False(store.TryWrite(stale, 4));
        Assert.Equal(4, store.Read().Left);
    }

    [Fact]
    public async Task Concurrent_buyers_never_oversell()
    {
        var store = new StockStore(50);

        var results = await Task.WhenAll(Enumerable.Range(0, 200)
            .Select(_ => Task.Run(() => store.TryBuy(1), TestContext.Current.CancellationToken)));

        Assert.Equal(50, results.Count(won => won));
        Assert.Equal(0, store.Read().Left);
    }
}

public class WaitingRoomTests
{
    [Fact]
    public void Buyers_are_admitted_in_order()
    {
        var room = new WaitingRoom(capacity: 1);

        Assert.Equal(0, room.Enter("a"));
        Assert.Equal(1, room.Enter("b"));
        Assert.Equal(2, room.Enter("c"));
        Assert.Equal(1, room.Enter("b"));      // a page refresh

        room.Leave("a");

        Assert.Equal(0, room.Enter("b"));
        Assert.Equal(1, room.Enter("c"));
    }
}

public class SolutionsTests
{
    [Theory]
    [InlineData(2, 3)]
    [InlineData(3, -1)]
    public void Adjacent_seats(int count, int expected) =>
        Assert.Equal(expected, Exercises.FindAdjacent([true, false, false, true, true], count));

    [Fact]
    public void Admission_rate() => Assert.Equal(400, Exercises.AdmissionPerSecond(2_000, 5));

    [Fact]
    public void Lock_order_does_not_depend_on_the_request_order() =>
        Assert.Equal(Exercises.LockOrder(["B2", "A1"]), Exercises.LockOrder(["A1", "B2", "A1"]));
}

public class HeartbeatTests
{
    private readonly FakeTimeProvider _clock = new();

    [Fact]
    public void A_silent_buyer_gives_up_the_slot_to_the_next_one()
    {
        var room = new ExpiringWaitingRoom(_clock, capacity: 1, TimeSpan.FromSeconds(30));
        Assert.Equal(0, room.Heartbeat("ann"));
        Assert.Equal(1, room.Heartbeat("bob"));

        _clock.Advance(TimeSpan.FromSeconds(20));
        Assert.Equal(1, room.Heartbeat("bob"));           // ann is silent, but not long enough
        _clock.Advance(TimeSpan.FromSeconds(10));

        Assert.Equal(0, room.Heartbeat("bob"));
        Assert.Equal(1, room.Heartbeat("ann"));           // coming back means queueing again
    }
}
