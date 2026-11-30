// Example: a double-entry ledger - entries are only appended and always sum to zero.
//
// Module: system-design/recipes/payment-system (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ledger"
namespace Payments.Examples;

public sealed record Entry(string TransactionId, string Account, long AmountCents);

#region ledger
public sealed class Ledger
{
    private readonly Lock _gate = new();
    private readonly List<Entry> _entries = [];
    private readonly HashSet<string> _posted = [];

    public IReadOnlyList<Entry> Entries => _entries;

    public long Balance(string account) =>
        _entries.Where(e => e.Account == account).Sum(e => e.AmountCents);

    // Money moves from one account to another: two entries, one transaction.
    public bool Transfer(string transactionId, string from, string to, long amountCents, bool allowOverdraft = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountCents);
        lock (_gate)
        {
            if (_posted.Contains(transactionId)) return true;                    // already done
            if (!allowOverdraft && Balance(from) < amountCents) return false;
            _entries.Add(new Entry(transactionId, from, -amountCents));
            _entries.Add(new Entry(transactionId, to, amountCents));
            _posted.Add(transactionId);
            return true;
        }
    }
}
#endregion
