namespace Shop.Mailing;

public sealed class Subscriber(string email, DateOnly lastSeen)
{
    public string Email { get; } = email;

    public DateOnly LastSeen { get; set; } = lastSeen;

    public override bool Equals(object? obj) =>
        obj is Subscriber other &&
        string.Equals(Email, other.Email, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode() => Email.GetHashCode();
}

public sealed class MailingList
{
    private readonly HashSet<Subscriber> _unique = new();
    private readonly List<Subscriber> _ordered = new();

    public List<Subscriber> Subscribers => _ordered;

    public bool Subscribe(string email, DateOnly today)
    {
        var subscriber = new Subscriber(email, today);
        _ordered.Add(subscriber);
        return _unique.Add(subscriber);
    }

    public Subscriber? Find(string email) =>
        _ordered.First(s => s.Email == email);

    public int RemoveInactive(DateOnly cutoff)
    {
        var removed = 0;

        foreach (var subscriber in _ordered.ToList())
        {
            if (subscriber.LastSeen < cutoff)
            {
                _ordered.Remove(subscriber);
                removed++;
            }
        }

        return removed;
    }
}
