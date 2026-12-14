namespace Shop.Tickets;

public interface IPaymentGateway
{
    Task ChargeAsync(string cardToken, decimal amount, CancellationToken ct);
}

public sealed record SeatsChanged(int EventId, int FreeSeats);

public sealed class ReservationService(
    IPaymentGateway payments, IReadOnlyDictionary<int, int> freeSeats, decimal seatPrice)
{
    private readonly Dictionary<int, int> _freeSeats = new(freeSeats);
    private readonly SemaphoreSlim _lock = new(1, 1);

    public event EventHandler<SeatsChanged>? Changed;

    public async Task<bool> ReserveAsync(
        int eventId, int count, string cardToken, CancellationToken ct = default)
    {
        if (_freeSeats[eventId] < count)
        {
            return false;
        }

        await _lock.WaitAsync(ct);

        await payments.ChargeAsync(cardToken, count * seatPrice, ct);
        _freeSeats[eventId] -= count;
        var left = _freeSeats[eventId];

        _lock.Release();

        Changed?.Invoke(this, new SeatsChanged(eventId, left));
        return true;
    }
}

public sealed class AvailabilityView : IDisposable
{
    private readonly int _eventId;
    private bool _disposed;

    public AvailabilityView(ReservationService service, int eventId)
    {
        _eventId = eventId;
        service.Changed += OnChanged;
    }

    public int? FreeSeats { get; private set; }

    public void Dispose() => _disposed = true;

    private void OnChanged(object? sender, SeatsChanged change)
    {
        if (!_disposed && change.EventId == _eventId)
        {
            FreeSeats = change.FreeSeats;
        }
    }
}
