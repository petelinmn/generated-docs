// Types that the changed components use; they are not part of any pull request.
namespace Review.Shared;

public sealed record User(int Id, string Name, string Bio);

public interface IUserApi
{
    Task<User> GetAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class StockFeed
{
    public decimal Current { get; private set; }

    public event Action<decimal>? PriceChanged;

    public int Subscribers => PriceChanged?.GetInvocationList().Length ?? 0;

    public void Publish(decimal price)
    {
        Current = price;
        PriceChanged?.Invoke(price);
    }
}
