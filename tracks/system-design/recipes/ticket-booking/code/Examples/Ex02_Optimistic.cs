// Example: optimistic concurrency - write only if the version has not changed.
//
// Module: system-design/recipes/ticket-booking (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Optimistic"
namespace Booking.Examples;

public sealed record Stock(int Left, long Version);

#region optimistic
public sealed class StockStore(int initial)
{
    private Stock _stock = new(initial, 0);

    public Stock Read() => Volatile.Read(ref _stock);

    // In a database: UPDATE ... SET left = @left, version = version + 1 WHERE version = @expected
    public bool TryWrite(Stock expected, int left) =>
        ReferenceEquals(
            Interlocked.CompareExchange(ref _stock, new Stock(left, expected.Version + 1), expected),
            expected);

    public bool TryBuy(int count, int maxAttempts = 1_000)
    {
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var current = Read();
            if (current.Left < count) return false;                  // sold out
            if (TryWrite(current, current.Left - count)) return true;
        }
        return false;                                                // too much contention
    }
}
#endregion
