// Fixed version of task 03. Tests: dotnet test --filter "FullyQualifiedName~SeatTests"
namespace Shop.Tickets.Fixed;

public interface IPaymentGateway
{
    Task ChargeAsync(string cardToken, decimal amount, CancellationToken ct);
}

public sealed record SeatsChanged(int EventId, int FreeSeats);

public sealed class ReservationService(
    IPaymentGateway payments, IReadOnlyDictionary<int, int> freeSeats, decimal seatPrice)
{
    private readonly Dictionary<int, int> _freeSeats = new(freeSeats);
    private readonly Lock _lock = new();

    public event EventHandler<SeatsChanged>? Changed;

    public async Task<bool> ReserveAsync(
        int eventId, int count, string cardToken, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        // Take the seats first: check and decrement are one atomic step, and no I/O happens under the lock.
        lock (_lock)
        {
            if (_freeSeats[eventId] < count)
            {
                return false;
            }

            _freeSeats[eventId] -= count;
        }

        try
        {
            await payments.ChargeAsync(cardToken, count * seatPrice, ct);
        }
        catch
        {
            // A timeout does not prove the card was not charged: a real system also needs an idempotency key.
            lock (_lock)
            {
                _freeSeats[eventId] += count;
            }

            throw;
        }

        int left;
        lock (_lock)
        {
            left = _freeSeats[eventId];
        }

        Changed?.Invoke(this, new SeatsChanged(eventId, left));
        return true;
    }
}

public sealed class AvailabilityView : IDisposable
{
    private readonly ReservationService _service;
    private readonly int _eventId;

    public AvailabilityView(ReservationService service, int eventId)
    {
        _service = service;
        _eventId = eventId;
        service.Changed += OnChanged;
    }

    public int? FreeSeats { get; private set; }

    public void Dispose() => _service.Changed -= OnChanged;

    private void OnChanged(object? sender, SeatsChanged change)
    {
        if (change.EventId == _eventId)
        {
            FreeSeats = change.FreeSeats;
        }
    }
}
