// Classes under test for the exercises of csharp/16-testing-unit; the tests are the solutions.
// Tests: dotnet test --filter "FullyQualifiedName~Ex"
namespace Solutions;

// Exercise 1
public static class DateRules
{
    public static bool IsLeapYear(int y) => (y % 4 == 0 && y % 100 != 0) || y % 400 == 0;
}

// Exercise 2
public class Account(decimal balance)
{
    public decimal Balance { get; private set; } = balance;

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > Balance) throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount;
    }
}

// Exercise 3
public static class Fizz
{
    public static string Of(int n) => (n % 3, n % 5) switch
    {
        (0, 0) => "FizzBuzz",
        (0, _) => "Fizz",
        (_, 0) => "Buzz",
        _ => n.ToString(),
    };
}

// Exercise 4
public interface INotifier { void Notify(string message); }

public class OrderService(INotifier notifier)
{
    public bool Place(decimal total)
    {
        if (total <= 0) return false;
        if (total > 100) notifier.Notify($"Big order: {total}");
        return true;
    }
}

// Exercise 5
public interface IRepo { Task<string?> FindAsync(int id, CancellationToken ct); }

public class Lookup(IRepo repo)
{
    public async Task<string> NameAsync(int id, CancellationToken ct) => await repo.FindAsync(id, ct) ?? "unknown";
}
