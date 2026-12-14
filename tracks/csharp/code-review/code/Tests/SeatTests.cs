// Task 03: each problem is shown on the original code and checked on the fixed one.
using System.Runtime.CompilerServices;
using Old = Shop.Tickets;
using New = Shop.Tickets.Fixed;

public class SeatTests
{
    // Charges finish only when the test says so, which makes every interleaving repeatable.
    private sealed class Gateway : Old.IPaymentGateway, New.IPaymentGateway
    {
        public List<(string Card, decimal Amount, TaskCompletionSource Done)> Charges { get; } = [];

        public Task ChargeAsync(string cardToken, decimal amount, CancellationToken ct)
        {
            var done = new TaskCompletionSource();
            Charges.Add((cardToken, amount, done));
            return done.Task;
        }

        public async Task CompleteAllAsync()
        {
            for (var i = 0; i < Charges.Count; i++)
            {
                Charges[i].Done.TrySetResult();
                await Task.Delay(20);
            }
        }
    }

    private static readonly Dictionary<int, int> Seats = new() { [1] = 1, [2] = 1 };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<T> Soon<T>(Task<T> task) => task.WaitAsync(TimeSpan.FromSeconds(5), Ct);

    [Fact]
    public async Task Original_sells_one_seat_twice()
    {
        var gateway = new Gateway();
        var service = new Old.ReservationService(gateway, Seats, 50m);

        var first = service.ReserveAsync(1, 1, "a", Ct);
        var second = service.ReserveAsync(1, 1, "b", Ct);
        await gateway.CompleteAllAsync();

        Assert.True(await Soon(first));
        Assert.True(await Soon(second));
        Assert.Equal(2, gateway.Charges.Count);
    }

    [Fact]
    public async Task Fixed_sells_one_seat_once()
    {
        var gateway = new Gateway();
        var service = new New.ReservationService(gateway, Seats, 50m);

        var first = service.ReserveAsync(1, 1, "a", Ct);
        var second = service.ReserveAsync(1, 1, "b", Ct);
        await gateway.CompleteAllAsync();

        Assert.True(await Soon(first));
        Assert.False(await Soon(second));
        Assert.Single(gateway.Charges);
    }

    [Fact]
    public async Task Original_stays_locked_after_a_declined_card()
    {
        var gateway = new Gateway();
        var service = new Old.ReservationService(gateway, Seats, 50m);

        var declined = service.ReserveAsync(1, 1, "a", Ct);
        gateway.Charges[0].Done.SetException(new InvalidOperationException("declined"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => declined);

        var next = service.ReserveAsync(2, 1, "b", Ct);
        await Task.Delay(100, Ct);

        Assert.False(next.IsCompleted);
        Assert.Single(gateway.Charges);
    }

    [Fact]
    public async Task Fixed_returns_the_seat_after_a_declined_card()
    {
        var gateway = new Gateway();
        var service = new New.ReservationService(gateway, Seats, 50m);

        var declined = service.ReserveAsync(1, 1, "a", Ct);
        gateway.Charges[0].Done.SetException(new InvalidOperationException("declined"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => declined);

        var next = service.ReserveAsync(1, 1, "b", Ct);
        gateway.Charges[1].Done.SetResult();

        Assert.True(await Soon(next));
    }

    [Fact]
    public async Task Original_accepts_a_negative_count()
    {
        var gateway = new Gateway();
        var service = new Old.ReservationService(gateway, Seats, 50m);
        using var view = new Old.AvailabilityView(service, 1);

        var call = service.ReserveAsync(1, -5, "a", Ct);
        await gateway.CompleteAllAsync();

        Assert.True(await Soon(call));
        Assert.Equal(-250m, gateway.Charges[0].Amount);
        Assert.Equal(6, view.FreeSeats);
    }

    [Fact]
    public async Task Fixed_rejects_a_negative_count()
    {
        var gateway = new Gateway();
        var service = new New.ReservationService(gateway, Seats, 50m);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.ReserveAsync(1, -5, "a", Ct));
        Assert.Empty(gateway.Charges);
    }

    [Fact]
    public async Task Original_makes_another_event_wait_for_the_payment()
    {
        var gateway = new Gateway();
        var service = new Old.ReservationService(gateway, Seats, 50m);

        var slow = service.ReserveAsync(1, 1, "a", Ct);
        var other = service.ReserveAsync(2, 1, "b", Ct);

        Assert.Single(gateway.Charges);
        await gateway.CompleteAllAsync();
        await Soon(slow);
        await Soon(other);
    }

    [Fact]
    public async Task Fixed_charges_both_events_at_once()
    {
        var gateway = new Gateway();
        var service = new New.ReservationService(gateway, Seats, 50m);

        var slow = service.ReserveAsync(1, 1, "a", Ct);
        var other = service.ReserveAsync(2, 1, "b", Ct);

        Assert.Equal(2, gateway.Charges.Count);
        await gateway.CompleteAllAsync();
        await Soon(slow);
        await Soon(other);
    }

    // A separate method, so that no local variable of the test keeps the view alive.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndCloseOldView(Old.ReservationService service)
    {
        var view = new Old.AvailabilityView(service, 1);
        view.Dispose();
        return new WeakReference(view);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndCloseNewView(New.ReservationService service)
    {
        var view = new New.AvailabilityView(service, 1);
        view.Dispose();
        return new WeakReference(view);
    }

    private static void CollectGarbage()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    [Fact]
    public void Original_keeps_a_disposed_view_in_memory()
    {
        var service = new Old.ReservationService(new Gateway(), Seats, 50m);
        var view = OpenAndCloseOldView(service);

        CollectGarbage();

        Assert.True(view.IsAlive);
        GC.KeepAlive(service);
    }

    [Fact]
    public void Fixed_releases_a_disposed_view()
    {
        var service = new New.ReservationService(new Gateway(), Seats, 50m);
        var view = OpenAndCloseNewView(service);

        CollectGarbage();

        Assert.False(view.IsAlive);
        GC.KeepAlive(service);
    }
}
