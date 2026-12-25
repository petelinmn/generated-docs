using Microsoft.Extensions.Time.Testing;
using Rides.Examples;
using Rides.Solutions;

namespace Rides.Tests;

public class GridTests
{
    [Fact]
    public void Finds_neighbours_across_a_cell_border_nearest_first()
    {
        var grid = new DriverGrid(cellKm: 1);
        grid.Update("near", new(1.05, 0.5));     // in the next cell
        grid.Update("same", new(0.5, 0.5));
        grid.Update("far", new(50, 50));

        var found = grid.Nearby(new(0.9, 0.5), radiusKm: 1);

        Assert.Equal(["near", "same"], found);
        Assert.Equal(2, grid.Examined);          // the distant driver was never looked at
    }

    [Fact]
    public void A_moved_driver_leaves_the_old_cell()
    {
        var grid = new DriverGrid(cellKm: 1);
        grid.Update("d", new(0, 0));
        grid.Update("d", new(10, 10));

        Assert.Empty(grid.Nearby(new(0, 0), 1));
        Assert.Equal(["d"], grid.Nearby(new(10, 10), 1));
    }
}

public class DispatchTests
{
    private readonly FakeTimeProvider _clock = new();
    private Dispatcher Create() => new(_clock, TimeSpan.FromSeconds(15));

    [Fact]
    public void A_driver_holds_one_offer_at_a_time()
    {
        var dispatcher = Create();

        Assert.Equal("a", dispatcher.Offer("r1", ["a", "b"]));
        Assert.Equal("b", dispatcher.Offer("r2", ["a", "b"]));
        Assert.Null(dispatcher.Offer("r3", ["a", "b"]));
    }

    [Fact]
    public void An_expired_offer_cannot_be_accepted_and_goes_to_the_next_driver()
    {
        var dispatcher = Create();
        dispatcher.Offer("r1", ["a"]);
        _clock.Advance(TimeSpan.FromSeconds(15));

        Assert.False(dispatcher.Accept("a", "r1"));
        Assert.Equal("b", dispatcher.Offer("r1", ["b", "a"]));
        Assert.True(dispatcher.Accept("b", "r1"));
    }

    [Fact]
    public void An_assigned_ride_is_not_offered_again()
    {
        var dispatcher = Create();
        dispatcher.Offer("r1", ["a"]);
        dispatcher.Accept("a", "r1");

        Assert.Null(dispatcher.Offer("r1", ["b"]));
        Assert.Null(dispatcher.Offer("r2", ["a"]));
    }
}

public class SolutionsTests
{
    [Fact]
    public void Update_rate() => Assert.Equal(250_000, Exercises.UpdatesPerSecond(1_000_000, 4));

    [Theory]
    [InlineData(0.2, 1, true)]
    [InlineData(0.01, 1, false)]
    [InlineData(0.01, 60, true)]
    public void Throttling(double movedKm, int seconds, bool send) =>
        Assert.Equal(send, Exercises.ShouldSend(new(0, 0), new(movedKm, 0), TimeSpan.FromSeconds(seconds), 0.05, TimeSpan.FromSeconds(30)));

    [Fact]
    public void Fare() => Assert.Equal(1_500, Exercises.FareCents(5, 10, 200, 100, 30, 1.5m));
}

public class GeohashTests
{
    [Fact]
    public void Encodes_a_known_point()
    {
        Assert.Equal("u4pruydqqvj", Geohash.Encode(57.64911, 10.40744, 11));
    }

    [Fact]
    public void A_shorter_hash_is_a_prefix_of_a_longer_one()
    {
        Assert.StartsWith(Geohash.Encode(55.75, 37.62, 5), Geohash.Encode(55.75, 37.62, 8));
    }

    [Fact]
    public void Close_points_across_a_border_may_share_no_prefix()
    {
        var west = Geohash.Encode(51.5, -0.0001, 6);
        var east = Geohash.Encode(51.5, 0.0001, 6);

        Assert.NotEqual(west[0], east[0]);
    }
}
