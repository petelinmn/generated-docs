// Fixed version of task 06. Tests: dotnet test --filter "FullyQualifiedName~MailingTests"
namespace Shop.Mailing.Fixed;

public sealed class Subscriber(string email, DateOnly lastSeen)
{
    public string Email { get; } = email;

    public DateOnly LastSeen { get; set; } = lastSeen;

    public override bool Equals(object? obj) =>
        obj is Subscriber other &&
        string.Equals(Email, other.Email, StringComparison.OrdinalIgnoreCase);

    // Objects that are equal must have equal hash codes, so the same comparison rule is used here.
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Email);
}

public sealed class MailingList
{
    private readonly HashSet<Subscriber> _unique = new();
    private readonly List<Subscriber> _ordered = new();

    // A wrapper, not the list itself: a caller cannot cast it back and change it.
    public IReadOnlyList<Subscriber> Subscribers => _ordered.AsReadOnly();

    public bool Subscribe(string email, DateOnly today)
    {
        var subscriber = new Subscriber(email, today);

        if (!_unique.Add(subscriber))
        {
            return false;
        }

        _ordered.Add(subscriber);
        return true;
    }

    public Subscriber? Find(string email) =>
        _ordered.FirstOrDefault(s => string.Equals(s.Email, email, StringComparison.OrdinalIgnoreCase));

    public int RemoveInactive(DateOnly cutoff)
    {
        _unique.RemoveWhere(s => s.LastSeen < cutoff);
        return _ordered.RemoveAll(s => s.LastSeen < cutoff);
    }
}
